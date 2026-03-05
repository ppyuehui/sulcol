using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Controls
{
	[DesignerGenerated]
	public class ctlTrayResult : UserControl
	{
		[ProgId("RowHeaderVisibleChangedEventArgs_NET.RowHeaderVisibleChangedEventArgs")]
		public sealed class RowHeaderVisibleChangedEventArgs : EventArgs
		{
			public bool aVisibility;

			public RowHeaderVisibleChangedEventArgs(ref bool aVisibility)
			{
				this.aVisibility = aVisibility;
			}
		}

		private enum eTrayRowInGrid
		{
			UsefulCapacity = 1,
			Flood,
			Systemlimit,
			Weirloading,
			DryDrop,
			PressureDrop,
			FlowParameter,
			DCFrothBkp,
			DCHeadLoss,
			DCVelocityPercent,
			DCVelocity,
			DCVelocityOld,
			VSF,
			MinFlowPath,
			Stability,
			HFTSRatio,
			SprayFactor,
			Weeping
		}

		public delegate void CaculationRequieredEventHandler(object Sender, EventArgs e);

		public delegate void SelectedTrayCaseChangedEventHandler(object Sender, EventArgs e);

		public delegate void RowHeaderVisibleChangedEventHandler(object Sender, RowHeaderVisibleChangedEventArgs e);

		private IContainer components;

		public ToolTip ToolTip1;

		[AccessedThroughProperty("cmdShowHeaderRow")]
		private Button _cmdShowHeaderRow;

		[AccessedThroughProperty("cmdHideHeaderRow")]
		private Button _cmdHideHeaderRow;

		[AccessedThroughProperty("hScrollCases")]
		private HScrollBar _hScrollCases;

		[AccessedThroughProperty("lblLiquidFlow")]
		private Label _lblLiquidFlow;

		[AccessedThroughProperty("lblGasFlow")]
		private Label _lblGasFlow;

		[AccessedThroughProperty("lblFlowMultiplierLiquid")]
		private Label _lblFlowMultiplierLiquid;

		[AccessedThroughProperty("lblFlowMultiplierGas")]
		private Label _lblFlowMultiplierGas;

		[AccessedThroughProperty("lblDescription")]
		private Label _lblDescription;

		[AccessedThroughProperty("fraCalculatedOutput")]
		private Panel _fraCalculatedOutput;

		[AccessedThroughProperty("epError")]
		private ErrorProvider _epError;

		[AccessedThroughProperty("epWarning")]
		private ErrorProvider _epWarning;

		[AccessedThroughProperty("grdResTray")]
		private GridViewAsFPSpread _grdResTray;

		[AccessedThroughProperty("Column1")]
		private DataGridViewTextBoxColumn _Column1;

		[AccessedThroughProperty("Column2")]
		private DataGridViewTextBoxColumn _Column2;

		[AccessedThroughProperty("Column3")]
		private DataGridViewTextBoxColumn _Column3;

		[AccessedThroughProperty("Column4")]
		private DataGridViewTextBoxColumn _Column4;

		[AccessedThroughProperty("Column5")]
		private DataGridViewTextBoxColumn _Column5;

		[AccessedThroughProperty("Column6")]
		private DataGridViewTextBoxColumn _Column6;

		[AccessedThroughProperty("CtlTrayCaseParameter5")]
		private ctlTrayCaseParameter _CtlTrayCaseParameter5;

		[AccessedThroughProperty("CtlTrayCaseParameter4")]
		private ctlTrayCaseParameter _CtlTrayCaseParameter4;

		[AccessedThroughProperty("CtlTrayCaseParameter3")]
		private ctlTrayCaseParameter _CtlTrayCaseParameter3;

		[AccessedThroughProperty("CtlTrayCaseParameter2")]
		private ctlTrayCaseParameter _CtlTrayCaseParameter2;

		[AccessedThroughProperty("CtlTrayCaseParameter1")]
		private ctlTrayCaseParameter _CtlTrayCaseParameter1;

		[AccessedThroughProperty("CtlTrayCaseParameter6")]
		private ctlTrayCaseParameter _CtlTrayCaseParameter6;

		private const short SS_BACKCOLORSTYLE_UNDERGRID = 1;

		private Collection mTrayCases;

		private CTrayGeometry mTrayGeometry;

		private Collection trayCaseParameterArray;

		private int mColouredColumnInGrid;

		private CGUIValue mGasFlowGui;

		private CGUIValue mLiquidFlowGui;

		private IErrorHandlerStrategy mErrorHandler;

		[AccessedThroughProperty("mDryDropUnitProperty")]
		private CProperty _mDryDropUnitProperty;

		private CaculationRequieredEventHandler CaculationRequieredEvent;

		private SelectedTrayCaseChangedEventHandler SelectedTrayCaseChangedEvent;

		private RowHeaderVisibleChangedEventHandler RowHeaderVisibleChangedEvent;

		[SpecialName]
		private DateTime _0024STATIC_0024grdResTray_MouseMoveEvent_002420211C1271_0024lastTime;

		[SpecialName]
		private short _0024STATIC_0024hScrollCases_Change_002420118_0024oldValue;

		[SpecialName]
		private StaticLocalInitFlag _0024STATIC_0024grdResTray_MouseMoveEvent_002420211C1271_0024lastTime_0024Init;

		internal virtual Button cmdShowHeaderRow
		{
			get
			{
				return _cmdShowHeaderRow;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdShowHeaderRow_Click;
				if (_cmdShowHeaderRow != null)
				{
					_cmdShowHeaderRow.Click -= value2;
				}
				_cmdShowHeaderRow = value;
				if (_cmdShowHeaderRow != null)
				{
					_cmdShowHeaderRow.Click += value2;
				}
			}
		}

		internal virtual Button cmdHideHeaderRow
		{
			get
			{
				return _cmdHideHeaderRow;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdHideHeaderRow_Click;
				if (_cmdHideHeaderRow != null)
				{
					_cmdHideHeaderRow.Click -= value2;
				}
				_cmdHideHeaderRow = value;
				if (_cmdHideHeaderRow != null)
				{
					_cmdHideHeaderRow.Click += value2;
				}
			}
		}

		internal virtual HScrollBar hScrollCases
		{
			get
			{
				return _hScrollCases;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ScrollEventHandler value2 = hScrollCases_Scroll;
				if (_hScrollCases != null)
				{
					_hScrollCases.Scroll -= value2;
				}
				_hScrollCases = value;
				if (_hScrollCases != null)
				{
					_hScrollCases.Scroll += value2;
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
				_lblLiquidFlow = value;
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
				_lblGasFlow = value;
			}
		}

		internal virtual Label lblFlowMultiplierLiquid
		{
			get
			{
				return _lblFlowMultiplierLiquid;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblFlowMultiplierLiquid = value;
			}
		}

		internal virtual Label lblFlowMultiplierGas
		{
			get
			{
				return _lblFlowMultiplierGas;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblFlowMultiplierGas = value;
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
				_lblDescription = value;
			}
		}

		internal virtual Panel fraCalculatedOutput
		{
			get
			{
				return _fraCalculatedOutput;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraCalculatedOutput = value;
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

		internal virtual GridViewAsFPSpread grdResTray
		{
			get
			{
				return _grdResTray;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = grdResTray_MouseMoveEvent;
				MouseEventHandler value3 = grdResTray_MouseUpEvent;
				EventHandler value4 = grdResTray_MouseLeave;
				if (_grdResTray != null)
				{
					_grdResTray.MouseMove -= value2;
					_grdResTray.MouseUp -= value3;
					_grdResTray.MouseLeave -= value4;
				}
				_grdResTray = value;
				if (_grdResTray != null)
				{
					_grdResTray.MouseMove += value2;
					_grdResTray.MouseUp += value3;
					_grdResTray.MouseLeave += value4;
				}
			}
		}

		internal virtual DataGridViewTextBoxColumn Column1
		{
			get
			{
				return _Column1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Column1 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn Column2
		{
			get
			{
				return _Column2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Column2 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn Column3
		{
			get
			{
				return _Column3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Column3 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn Column4
		{
			get
			{
				return _Column4;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Column4 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn Column5
		{
			get
			{
				return _Column5;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Column5 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn Column6
		{
			get
			{
				return _Column6;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Column6 = value;
			}
		}

		internal virtual ctlTrayCaseParameter CtlTrayCaseParameter5
		{
			get
			{
				return _CtlTrayCaseParameter5;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ctlTrayCaseParameter.PartClickedEventHandler obj = ctlTrayCaseParameter_Click;
				EventHandler value2 = ctlTrayCaseParameter_Click;
				ctlTrayCaseParameter.CalculationRequiredEventHandler obj2 = ctlTrayCaseParameter_CalculationRequiered;
				if (_CtlTrayCaseParameter5 != null)
				{
					_CtlTrayCaseParameter5.PartClicked -= obj;
					_CtlTrayCaseParameter5.Click -= value2;
					_CtlTrayCaseParameter5.CalculationRequired -= obj2;
				}
				_CtlTrayCaseParameter5 = value;
				if (_CtlTrayCaseParameter5 != null)
				{
					_CtlTrayCaseParameter5.PartClicked += obj;
					_CtlTrayCaseParameter5.Click += value2;
					_CtlTrayCaseParameter5.CalculationRequired += obj2;
				}
			}
		}

		internal virtual ctlTrayCaseParameter CtlTrayCaseParameter4
		{
			get
			{
				return _CtlTrayCaseParameter4;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ctlTrayCaseParameter.PartClickedEventHandler obj = ctlTrayCaseParameter_Click;
				EventHandler value2 = ctlTrayCaseParameter_Click;
				ctlTrayCaseParameter.CalculationRequiredEventHandler obj2 = ctlTrayCaseParameter_CalculationRequiered;
				if (_CtlTrayCaseParameter4 != null)
				{
					_CtlTrayCaseParameter4.PartClicked -= obj;
					_CtlTrayCaseParameter4.Click -= value2;
					_CtlTrayCaseParameter4.CalculationRequired -= obj2;
				}
				_CtlTrayCaseParameter4 = value;
				if (_CtlTrayCaseParameter4 != null)
				{
					_CtlTrayCaseParameter4.PartClicked += obj;
					_CtlTrayCaseParameter4.Click += value2;
					_CtlTrayCaseParameter4.CalculationRequired += obj2;
				}
			}
		}

		internal virtual ctlTrayCaseParameter CtlTrayCaseParameter3
		{
			get
			{
				return _CtlTrayCaseParameter3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ctlTrayCaseParameter.PartClickedEventHandler obj = ctlTrayCaseParameter_Click;
				EventHandler value2 = ctlTrayCaseParameter_Click;
				ctlTrayCaseParameter.CalculationRequiredEventHandler obj2 = ctlTrayCaseParameter_CalculationRequiered;
				if (_CtlTrayCaseParameter3 != null)
				{
					_CtlTrayCaseParameter3.PartClicked -= obj;
					_CtlTrayCaseParameter3.Click -= value2;
					_CtlTrayCaseParameter3.CalculationRequired -= obj2;
				}
				_CtlTrayCaseParameter3 = value;
				if (_CtlTrayCaseParameter3 != null)
				{
					_CtlTrayCaseParameter3.PartClicked += obj;
					_CtlTrayCaseParameter3.Click += value2;
					_CtlTrayCaseParameter3.CalculationRequired += obj2;
				}
			}
		}

		internal virtual ctlTrayCaseParameter CtlTrayCaseParameter2
		{
			get
			{
				return _CtlTrayCaseParameter2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ctlTrayCaseParameter.PartClickedEventHandler obj = ctlTrayCaseParameter_Click;
				EventHandler value2 = ctlTrayCaseParameter_Click;
				ctlTrayCaseParameter.CalculationRequiredEventHandler obj2 = ctlTrayCaseParameter_CalculationRequiered;
				if (_CtlTrayCaseParameter2 != null)
				{
					_CtlTrayCaseParameter2.PartClicked -= obj;
					_CtlTrayCaseParameter2.Click -= value2;
					_CtlTrayCaseParameter2.CalculationRequired -= obj2;
				}
				_CtlTrayCaseParameter2 = value;
				if (_CtlTrayCaseParameter2 != null)
				{
					_CtlTrayCaseParameter2.PartClicked += obj;
					_CtlTrayCaseParameter2.Click += value2;
					_CtlTrayCaseParameter2.CalculationRequired += obj2;
				}
			}
		}

		internal virtual ctlTrayCaseParameter CtlTrayCaseParameter1
		{
			get
			{
				return _CtlTrayCaseParameter1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ctlTrayCaseParameter.PartClickedEventHandler obj = ctlTrayCaseParameter_Click;
				EventHandler value2 = ctlTrayCaseParameter_Click;
				ctlTrayCaseParameter.CalculationRequiredEventHandler obj2 = ctlTrayCaseParameter_CalculationRequiered;
				if (_CtlTrayCaseParameter1 != null)
				{
					_CtlTrayCaseParameter1.PartClicked -= obj;
					_CtlTrayCaseParameter1.Click -= value2;
					_CtlTrayCaseParameter1.CalculationRequired -= obj2;
				}
				_CtlTrayCaseParameter1 = value;
				if (_CtlTrayCaseParameter1 != null)
				{
					_CtlTrayCaseParameter1.PartClicked += obj;
					_CtlTrayCaseParameter1.Click += value2;
					_CtlTrayCaseParameter1.CalculationRequired += obj2;
				}
			}
		}

		internal virtual ctlTrayCaseParameter CtlTrayCaseParameter6
		{
			get
			{
				return _CtlTrayCaseParameter6;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ctlTrayCaseParameter.PartClickedEventHandler obj = ctlTrayCaseParameter_Click;
				EventHandler value2 = ctlTrayCaseParameter_Click;
				ctlTrayCaseParameter.CalculationRequiredEventHandler obj2 = ctlTrayCaseParameter_CalculationRequiered;
				if (_CtlTrayCaseParameter6 != null)
				{
					_CtlTrayCaseParameter6.PartClicked -= obj;
					_CtlTrayCaseParameter6.Click -= value2;
					_CtlTrayCaseParameter6.CalculationRequired -= obj2;
				}
				_CtlTrayCaseParameter6 = value;
				if (_CtlTrayCaseParameter6 != null)
				{
					_CtlTrayCaseParameter6.PartClicked += obj;
					_CtlTrayCaseParameter6.Click += value2;
					_CtlTrayCaseParameter6.CalculationRequired += obj2;
				}
			}
		}

		private virtual CProperty mDryDropUnitProperty
		{
			get
			{
				return _mDryDropUnitProperty;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CProperty.ChangedEventHandler obj = mDryDropUnitProperty_Changed;
				if (_mDryDropUnitProperty != null)
				{
					_mDryDropUnitProperty.Changed -= obj;
				}
				_mDryDropUnitProperty = value;
				if (_mDryDropUnitProperty != null)
				{
					_mDryDropUnitProperty.Changed += obj;
				}
			}
		}

		public int SelectedTrayCaseIndex
		{
			get
			{
				if (DesignMode)
				{
					return 0;
				}
				int num = checked(mColouredColumnInGrid + hScrollCases.Value);
				if (num < 1)
				{
					num = 1;
					SetColumnIndexByTrayCaseIndexAndUpdateGrid(num);
				}
				if (num > mTrayCases.Count)
				{
					num = mTrayCases.Count;
					SetColumnIndexByTrayCaseIndexAndUpdateGrid(num);
				}
				return num;
			}
			set
			{
				SetColumnIndexByTrayCaseIndexAndUpdateGrid(value);
			}
		}

		public event CaculationRequieredEventHandler CaculationRequiered
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				CaculationRequieredEvent = (CaculationRequieredEventHandler)Delegate.Combine(CaculationRequieredEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				CaculationRequieredEvent = (CaculationRequieredEventHandler)Delegate.Remove(CaculationRequieredEvent, value);
			}
		}

		public event SelectedTrayCaseChangedEventHandler SelectedTrayCaseChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				SelectedTrayCaseChangedEvent = (SelectedTrayCaseChangedEventHandler)Delegate.Combine(SelectedTrayCaseChangedEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				SelectedTrayCaseChangedEvent = (SelectedTrayCaseChangedEventHandler)Delegate.Remove(SelectedTrayCaseChangedEvent, value);
			}
		}

		public event RowHeaderVisibleChangedEventHandler RowHeaderVisibleChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				RowHeaderVisibleChangedEvent = (RowHeaderVisibleChangedEventHandler)Delegate.Combine(RowHeaderVisibleChangedEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				RowHeaderVisibleChangedEvent = (RowHeaderVisibleChangedEventHandler)Delegate.Remove(RowHeaderVisibleChangedEvent, value);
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
			this.cmdHideHeaderRow = new System.Windows.Forms.Button();
			this.fraCalculatedOutput = new System.Windows.Forms.Panel();
			this.CtlTrayCaseParameter5 = new Sulzer.Sultech.Controls.ctlTrayCaseParameter();
			this.CtlTrayCaseParameter4 = new Sulzer.Sultech.Controls.ctlTrayCaseParameter();
			this.CtlTrayCaseParameter3 = new Sulzer.Sultech.Controls.ctlTrayCaseParameter();
			this.CtlTrayCaseParameter2 = new Sulzer.Sultech.Controls.ctlTrayCaseParameter();
			this.CtlTrayCaseParameter1 = new Sulzer.Sultech.Controls.ctlTrayCaseParameter();
			this.cmdShowHeaderRow = new System.Windows.Forms.Button();
			this.hScrollCases = new System.Windows.Forms.HScrollBar();
			this.grdResTray = new Sulzer.Sultech.Controls.GridViewAsFPSpread();
			this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.lblLiquidFlow = new System.Windows.Forms.Label();
			this.lblGasFlow = new System.Windows.Forms.Label();
			this.lblFlowMultiplierLiquid = new System.Windows.Forms.Label();
			this.lblFlowMultiplierGas = new System.Windows.Forms.Label();
			this.lblDescription = new System.Windows.Forms.Label();
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.epWarning = new System.Windows.Forms.ErrorProvider(this.components);
			this.CtlTrayCaseParameter6 = new Sulzer.Sultech.Controls.ctlTrayCaseParameter();
			this.fraCalculatedOutput.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.grdResTray).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).BeginInit();
			this.SuspendLayout();
			this.cmdHideHeaderRow.BackColor = System.Drawing.SystemColors.Control;
			this.cmdHideHeaderRow.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdHideHeaderRow.ForeColor = System.Drawing.SystemColors.ControlText;
			System.Drawing.Point point2 = (this.cmdHideHeaderRow.Location = new System.Drawing.Point(132, -1));
			this.cmdHideHeaderRow.Name = "cmdHideHeaderRow";
			this.cmdHideHeaderRow.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.cmdHideHeaderRow.Size = new System.Drawing.Size(22, 22));
			this.cmdHideHeaderRow.TabIndex = 15;
			this.cmdHideHeaderRow.Text = "<";
			this.ToolTip1.SetToolTip(this.cmdHideHeaderRow, "Hide row header");
			this.cmdHideHeaderRow.UseVisualStyleBackColor = false;
			this.fraCalculatedOutput.BackColor = System.Drawing.SystemColors.Control;
			this.fraCalculatedOutput.Controls.Add(this.CtlTrayCaseParameter6);
			this.fraCalculatedOutput.Controls.Add(this.CtlTrayCaseParameter5);
			this.fraCalculatedOutput.Controls.Add(this.CtlTrayCaseParameter4);
			this.fraCalculatedOutput.Controls.Add(this.CtlTrayCaseParameter3);
			this.fraCalculatedOutput.Controls.Add(this.CtlTrayCaseParameter2);
			this.fraCalculatedOutput.Controls.Add(this.CtlTrayCaseParameter1);
			this.fraCalculatedOutput.Controls.Add(this.cmdShowHeaderRow);
			this.fraCalculatedOutput.Controls.Add(this.cmdHideHeaderRow);
			this.fraCalculatedOutput.Controls.Add(this.hScrollCases);
			this.fraCalculatedOutput.Controls.Add(this.grdResTray);
			this.fraCalculatedOutput.Controls.Add(this.lblLiquidFlow);
			this.fraCalculatedOutput.Controls.Add(this.lblGasFlow);
			this.fraCalculatedOutput.Controls.Add(this.lblFlowMultiplierLiquid);
			this.fraCalculatedOutput.Controls.Add(this.lblFlowMultiplierGas);
			this.fraCalculatedOutput.Controls.Add(this.lblDescription);
			this.fraCalculatedOutput.Cursor = System.Windows.Forms.Cursors.Default;
			this.fraCalculatedOutput.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraCalculatedOutput.Location = new System.Drawing.Point(0, 0));
			this.fraCalculatedOutput.Name = "fraCalculatedOutput";
			this.fraCalculatedOutput.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraCalculatedOutput.Size = new System.Drawing.Size(517, 412));
			this.fraCalculatedOutput.TabIndex = 0;
			point2 = (this.CtlTrayCaseParameter5.Location = new System.Drawing.Point(393, 21));
			this.CtlTrayCaseParameter5.Name = "CtlTrayCaseParameter5";
			size2 = (this.CtlTrayCaseParameter5.Size = new System.Drawing.Size(61, 95));
			this.CtlTrayCaseParameter5.TabIndex = 22;
			point2 = (this.CtlTrayCaseParameter4.Location = new System.Drawing.Point(333, 21));
			this.CtlTrayCaseParameter4.Name = "CtlTrayCaseParameter4";
			size2 = (this.CtlTrayCaseParameter4.Size = new System.Drawing.Size(61, 95));
			this.CtlTrayCaseParameter4.TabIndex = 21;
			point2 = (this.CtlTrayCaseParameter3.Location = new System.Drawing.Point(273, 21));
			this.CtlTrayCaseParameter3.Name = "CtlTrayCaseParameter3";
			size2 = (this.CtlTrayCaseParameter3.Size = new System.Drawing.Size(61, 95));
			this.CtlTrayCaseParameter3.TabIndex = 20;
			point2 = (this.CtlTrayCaseParameter2.Location = new System.Drawing.Point(213, 21));
			this.CtlTrayCaseParameter2.Name = "CtlTrayCaseParameter2";
			size2 = (this.CtlTrayCaseParameter2.Size = new System.Drawing.Size(61, 95));
			this.CtlTrayCaseParameter2.TabIndex = 19;
			point2 = (this.CtlTrayCaseParameter1.Location = new System.Drawing.Point(153, 21));
			this.CtlTrayCaseParameter1.Name = "CtlTrayCaseParameter1";
			size2 = (this.CtlTrayCaseParameter1.Size = new System.Drawing.Size(61, 95));
			this.CtlTrayCaseParameter1.TabIndex = 18;
			this.cmdShowHeaderRow.BackColor = System.Drawing.SystemColors.Control;
			this.cmdShowHeaderRow.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdShowHeaderRow.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdShowHeaderRow.Location = new System.Drawing.Point(1, -1));
			this.cmdShowHeaderRow.Name = "cmdShowHeaderRow";
			this.cmdShowHeaderRow.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdShowHeaderRow.Size = new System.Drawing.Size(22, 22));
			this.cmdShowHeaderRow.TabIndex = 16;
			this.cmdShowHeaderRow.Text = ">";
			this.cmdShowHeaderRow.UseVisualStyleBackColor = false;
			this.cmdShowHeaderRow.Visible = false;
			this.hScrollCases.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.hScrollCases.Cursor = System.Windows.Forms.Cursors.Default;
			this.hScrollCases.LargeChange = 1;
			point2 = (this.hScrollCases.Location = new System.Drawing.Point(153, 0));
			this.hScrollCases.Maximum = 32767;
			this.hScrollCases.Name = "hScrollCases";
			this.hScrollCases.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.hScrollCases.Size = new System.Drawing.Size(361, 22));
			this.hScrollCases.TabIndex = 8;
			this.hScrollCases.TabStop = true;
			this.hScrollCases.Visible = false;
			this.grdResTray.AllowUserToAddRows = false;
			this.grdResTray.AllowUserToDeleteRows = false;
			this.grdResTray.AllowUserToResizeColumns = false;
			this.grdResTray.AllowUserToResizeRows = false;
			this.grdResTray.BackgroundColor = System.Drawing.SystemColors.Control;
			this.grdResTray.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.grdResTray.ColumnHeadersVisible = false;
			this.grdResTray.Columns.AddRange(this.Column1, this.Column2, this.Column3, this.Column4, this.Column5, this.Column6);
			point2 = (this.grdResTray.Location = new System.Drawing.Point(0, 116));
			this.grdResTray.Name = "grdResTray";
			this.grdResTray.ReadOnly = true;
			this.grdResTray.RowHeadersWidth = 153;
			this.grdResTray.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
			this.grdResTray.RowTemplate.Height = 17;
			this.grdResTray.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
			this.grdResTray.ShowCellToolTips = false;
			size2 = (this.grdResTray.Size = new System.Drawing.Size(517, 294));
			this.grdResTray.TabIndex = 17;
			this.grdResTray.WrapperCellBackColor = System.Drawing.Color.Empty;
			this.grdResTray.WrapperCellForeColor = System.Drawing.Color.Empty;
			this.grdResTray.WrapperCol = 1;
			this.grdResTray.WrapperMaxCols = 6;
			this.grdResTray.WrapperMaxRows = 18;
			this.grdResTray.WrapperRow = 1;
			this.grdResTray.WrapperRowHidden = false;
			this.grdResTray.WrapperValue = null;
			this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
			this.Column1.HeaderText = "Column1";
			this.Column1.Name = "Column1";
			this.Column1.ReadOnly = true;
			this.Column1.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.Column1.Width = 60;
			this.Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
			this.Column2.HeaderText = "Column2";
			this.Column2.Name = "Column2";
			this.Column2.ReadOnly = true;
			this.Column2.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.Column2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.Column2.Width = 60;
			this.Column3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
			this.Column3.HeaderText = "Column3";
			this.Column3.Name = "Column3";
			this.Column3.ReadOnly = true;
			this.Column3.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.Column3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.Column3.Width = 60;
			this.Column4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
			this.Column4.HeaderText = "Column4";
			this.Column4.Name = "Column4";
			this.Column4.ReadOnly = true;
			this.Column4.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.Column4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.Column4.Width = 60;
			this.Column5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
			this.Column5.HeaderText = "Column5";
			this.Column5.Name = "Column5";
			this.Column5.ReadOnly = true;
			this.Column5.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.Column5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.Column5.Width = 60;
			this.Column6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
			this.Column6.HeaderText = "Column6";
			this.Column6.Name = "Column6";
			this.Column6.ReadOnly = true;
			this.Column6.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.Column6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.Column6.Width = 60;
			this.lblLiquidFlow.BackColor = System.Drawing.SystemColors.Control;
			this.lblLiquidFlow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblLiquidFlow.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblLiquidFlow.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblLiquidFlow.Location = new System.Drawing.Point(0, 96));
			this.lblLiquidFlow.Name = "lblLiquidFlow";
			this.lblLiquidFlow.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblLiquidFlow.Size = new System.Drawing.Size(154, 20));
			this.lblLiquidFlow.TabIndex = 13;
			this.lblLiquidFlow.Text = "Liquid Flow [...]";
			this.lblLiquidFlow.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.lblGasFlow.BackColor = System.Drawing.SystemColors.Control;
			this.lblGasFlow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblGasFlow.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblGasFlow.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblGasFlow.Location = new System.Drawing.Point(0, 77));
			this.lblGasFlow.Name = "lblGasFlow";
			this.lblGasFlow.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblGasFlow.Size = new System.Drawing.Size(154, 20));
			this.lblGasFlow.TabIndex = 12;
			this.lblGasFlow.Text = "Gas Flow [...]";
			this.lblGasFlow.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.lblFlowMultiplierLiquid.BackColor = System.Drawing.SystemColors.Control;
			this.lblFlowMultiplierLiquid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblFlowMultiplierLiquid.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFlowMultiplierLiquid.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblFlowMultiplierLiquid.Location = new System.Drawing.Point(0, 58));
			this.lblFlowMultiplierLiquid.Name = "lblFlowMultiplierLiquid";
			this.lblFlowMultiplierLiquid.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFlowMultiplierLiquid.Size = new System.Drawing.Size(154, 20));
			this.lblFlowMultiplierLiquid.TabIndex = 11;
			this.lblFlowMultiplierLiquid.Text = "Flow Multiplier Liquid [%]";
			this.lblFlowMultiplierLiquid.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.lblFlowMultiplierGas.BackColor = System.Drawing.SystemColors.Control;
			this.lblFlowMultiplierGas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblFlowMultiplierGas.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFlowMultiplierGas.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblFlowMultiplierGas.Location = new System.Drawing.Point(0, 39));
			this.lblFlowMultiplierGas.Name = "lblFlowMultiplierGas";
			this.lblFlowMultiplierGas.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFlowMultiplierGas.Size = new System.Drawing.Size(154, 20));
			this.lblFlowMultiplierGas.TabIndex = 10;
			this.lblFlowMultiplierGas.Text = "Flow Multiplier Gas [%]";
			this.lblFlowMultiplierGas.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.lblDescription.BackColor = System.Drawing.SystemColors.Control;
			this.lblDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblDescription.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDescription.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblDescription.Location = new System.Drawing.Point(0, 21));
			this.lblDescription.Name = "lblDescription";
			this.lblDescription.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDescription.Size = new System.Drawing.Size(154, 19));
			this.lblDescription.TabIndex = 9;
			this.lblDescription.Text = "Load";
			this.lblDescription.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.epError.BlinkRate = 0;
			this.epError.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epError.ContainerControl = this;
			this.epWarning.BlinkRate = 0;
			this.epWarning.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epWarning.ContainerControl = this;
			point2 = (this.CtlTrayCaseParameter6.Location = new System.Drawing.Point(452, 21));
			this.CtlTrayCaseParameter6.Name = "CtlTrayCaseParameter7";
			size2 = (this.CtlTrayCaseParameter6.Size = new System.Drawing.Size(61, 95));
			this.CtlTrayCaseParameter6.TabIndex = 23;
			this.Controls.Add(this.fraCalculatedOutput);
			this.Name = "ctlTrayResult";
			size2 = (this.Size = new System.Drawing.Size(522, 417));
			this.fraCalculatedOutput.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.grdResTray).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).EndInit();
			this.ResumeLayout(false);
		}

		public void HeaderRowVisible(ref bool aVisible)
		{
			ctlTrayCaseParameter ctlTrayCaseParameter2 = null;
			lblDescription.Visible = aVisible;
			lblFlowMultiplierGas.Visible = aVisible;
			lblFlowMultiplierLiquid.Visible = aVisible;
			lblGasFlow.Visible = aVisible;
			lblLiquidFlow.Visible = aVisible;
			grdResTray.SuspendLayout();
			grdResTray.PushCurrentCell();
			grdResTray.WrapperCol = 0;
			grdResTray.WrapperColHidden = !aVisible;
			grdResTray.PopCurrentCell();
			checked
			{
				short num = (short)trayCaseParameterArray.Count;
				for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					ctlTrayCaseParameter ctlTrayCaseParameter3 = (ctlTrayCaseParameter)trayCaseParameterArray[num2];
					if (num2 == 1)
					{
						if (aVisible)
						{
							ctlTrayCaseParameter3.Left = lblDescription.Right - 1;
						}
						else
						{
							ctlTrayCaseParameter3.Left = 0;
						}
					}
					else
					{
						ctlTrayCaseParameter3.Left = ctlTrayCaseParameter2.Right - 1;
					}
					ctlTrayCaseParameter2 = ctlTrayCaseParameter3;
				}
				grdResTray.ResumeLayout();
				if (aVisible)
				{
					hScrollCases.Left = ((ctlTrayCaseParameter)trayCaseParameterArray[1]).Left;
					hScrollCases.Width = grdResTray.Right - hScrollCases.Left;
				}
				else
				{
					hScrollCases.Left = cmdShowHeaderRow.Right;
					hScrollCases.Width = grdResTray.Right - hScrollCases.Left;
				}
				cmdHideHeaderRow.Visible = aVisible;
				cmdShowHeaderRow.Visible = !aVisible;
				mdlSulcolGlobals.Properties.get_Prop("HideRowHeader").Value = Conversions.ToString(aVisible);
				RowHeaderVisibleChangedEvent?.Invoke(this, new RowHeaderVisibleChangedEventArgs(ref aVisible));
			}
		}

		private void cmdHideHeaderRow_Click(object eventSender, EventArgs eventArgs)
		{
			bool aVisible = false;
			HeaderRowVisible(ref aVisible);
		}

		private void cmdShowHeaderRow_Click(object eventSender, EventArgs eventArgs)
		{
			bool aVisible = true;
			HeaderRowVisible(ref aVisible);
		}

		private void grdResTray_MouseLeave(object sender, EventArgs e)
		{
			ToolTip1.SetToolTip(grdResTray, string.Empty);
		}

		private void grdResTray_MouseUpEvent(object eventSender, MouseEventArgs eventArgs)
		{
			int outRowIndex = default(int);
			grdResTray.WrapperGetCellFromScreenCoord(ref mColouredColumnInGrid, ref outRowIndex, eventArgs.X, eventArgs.Y);
			SelectedTrayCaseChangedEvent?.Invoke(this, null);
			SetGridBackgroundColor();
		}

		private void grdResTray_MouseMoveEvent(object eventSender, MouseEventArgs eventArgs)
		{
			Monitor.Enter(_0024STATIC_0024grdResTray_MouseMoveEvent_002420211C1271_0024lastTime_0024Init);
			try
			{
				if (_0024STATIC_0024grdResTray_MouseMoveEvent_002420211C1271_0024lastTime_0024Init.State == 0)
				{
					_0024STATIC_0024grdResTray_MouseMoveEvent_002420211C1271_0024lastTime_0024Init.State = 2;
					ref DateTime reference = ref _0024STATIC_0024grdResTray_MouseMoveEvent_002420211C1271_0024lastTime;
					reference = new DateTime(2000, 1, 1);
				}
				else if (_0024STATIC_0024grdResTray_MouseMoveEvent_002420211C1271_0024lastTime_0024Init.State == 2)
				{
					throw new IncompleteInitialization();
				}
			}
			finally
			{
				_0024STATIC_0024grdResTray_MouseMoveEvent_002420211C1271_0024lastTime_0024Init.State = 1;
				Monitor.Exit(_0024STATIC_0024grdResTray_MouseMoveEvent_002420211C1271_0024lastTime_0024Init);
			}
			TimeSpan timeSpan = DateAndTime.Now - _0024STATIC_0024grdResTray_MouseMoveEvent_002420211C1271_0024lastTime;
			TimeSpan timeSpan2 = new TimeSpan(0, 0, 0, 0, 50);
			if (!(timeSpan < timeSpan2))
			{
				_0024STATIC_0024grdResTray_MouseMoveEvent_002420211C1271_0024lastTime = DateAndTime.Now;
				int outColumnIndex = default(int);
				int outRowIndex = default(int);
				grdResTray.WrapperGetCellFromScreenCoord(ref outColumnIndex, ref outRowIndex, eventArgs.X, eventArgs.Y);
				if (outRowIndex >= 0)
				{
					SetResultGridTooltipInformation((eTrayRowInGrid)checked(outRowIndex + 1), (CTrayResultElement)NewLateBinding.LateGet(mTrayCases[SelectedTrayCaseIndex], null, "ResultElement", new object[0], null, null, null));
				}
			}
		}

		public void Init(CSection aSection)
		{
			SpecialInit(aSection.trayCases, aSection.TrayGeometryData);
		}

		private void SpecialInit(Collection aTrayCases, CTrayGeometry aTrayGeometry)
		{
			hScrollCases.Value = 0;
			mColouredColumnInGrid = 1;
			mTrayCases = aTrayCases;
			mTrayGeometry = aTrayGeometry;
			mDryDropUnitProperty = mdlSulcolGlobals.Properties.get_Prop("DryDropUnit");
			InitComponent();
		}

		public override void Refresh()
		{
			FillGrid();
		}

		private void InitComponent()
		{
			DisposeGuiValues();
			mGasFlowGui = new CGUIValue();
			mGasFlowGui.Init(ValueFactory.CreateLoadValue(), mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectUnitTypeLabel(lblGasFlow);
			mLiquidFlowGui = new CGUIValue();
			mLiquidFlowGui.Init(ValueFactory.CreateLoadValue(), mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectUnitTypeLabel(lblLiquidFlow);
		}

		private void SetColumnIndexByTrayCaseIndexAndUpdateGrid(int aTrayCaseIndex)
		{
			mColouredColumnInGrid = checked(aTrayCaseIndex - hScrollCases.Value);
			SetGridBackgroundColor();
		}

		private void ctlTrayCaseParameter_CalculationRequiered(object Sender, EventArgs e)
		{
			CaculationRequieredEvent?.Invoke(this, null);
		}

		private void ctlTrayCaseParameter_Click(object Sender, EventArgs e)
		{
			string name = ((ctlTrayCaseParameter)Sender).Name;
			string value = name.Substring("ctlTrayCaseParameter".Length);
			SelectedTrayCaseIndex = checked(Conversions.ToShort(value) + hScrollCases.Value);
			SelectedTrayCaseChangedEvent?.Invoke(this, null);
		}

		private void SetResultGridTooltipInformation(eTrayRowInGrid aCurrentRow, CTrayResultElement aResultElement)
		{
			CValue cValue = null;
			bool isShellCsDesign = mTrayGeometry.IsShellCsDesign;
			if (mTrayGeometry.IsBaffleTrayDesign)
			{
				switch (aCurrentRow)
				{
				case eTrayRowInGrid.Flood:
					cValue = aResultElement.Flood;
					break;
				case eTrayRowInGrid.Systemlimit:
					cValue = aResultElement.Systemlimit;
					break;
				case eTrayRowInGrid.PressureDrop:
					cValue = aResultElement.PressureDrop;
					break;
				case eTrayRowInGrid.FlowParameter:
					cValue = aResultElement.FlowParameter;
					break;
				case eTrayRowInGrid.DCHeadLoss:
					if (Operators.CompareString(mTrayGeometry.TrayType.RawValue, "Dualflow", TextCompare: false) != 0)
					{
						cValue = aResultElement.ClearLiquidHeight;
					}
					break;
				case eTrayRowInGrid.DCVelocityPercent:
					if (Operators.CompareString(mTrayGeometry.TrayType.RawValue, "Showerdeck", TextCompare: false) == 0)
					{
						cValue = aResultElement.FractionThroughHoles;
					}
					break;
				}
			}
			else
			{
				switch (aCurrentRow)
				{
				case eTrayRowInGrid.UsefulCapacity:
					cValue = aResultElement.UsefulCapacity;
					break;
				case eTrayRowInGrid.Flood:
					cValue = aResultElement.Flood;
					break;
				case eTrayRowInGrid.Systemlimit:
					cValue = aResultElement.Systemlimit;
					break;
				case eTrayRowInGrid.Weirloading:
					cValue = aResultElement.WeirLoading;
					break;
				case eTrayRowInGrid.DryDrop:
					cValue = ((Operators.CompareString(mdlSulcolGlobals.Properties.get_Prop("DryDropUnit").Value, mdlSulcolGlobals.DryDropUnit.optDryTrayDpUnitMmIn.ToString(), TextCompare: false) != 0) ? aResultElement.DryDropHotLiquid : aResultElement.DryDrop);
					break;
				case eTrayRowInGrid.PressureDrop:
					cValue = aResultElement.PressureDrop;
					break;
				case eTrayRowInGrid.FlowParameter:
					cValue = aResultElement.FlowParameter;
					break;
				case eTrayRowInGrid.DCFrothBkp:
					cValue = aResultElement.DCFrothBackupInPercent;
					break;
				case eTrayRowInGrid.DCHeadLoss:
					cValue = aResultElement.DCHeadLoss;
					break;
				case eTrayRowInGrid.DCVelocityPercent:
					cValue = aResultElement.DCVelocityInPercent;
					break;
				case eTrayRowInGrid.DCVelocity:
					cValue = aResultElement.DCVelocity;
					break;
				case eTrayRowInGrid.DCVelocityOld:
					cValue = ((!isShellCsDesign) ? aResultElement.DCVelocityOldInPercent : null);
					break;
				case eTrayRowInGrid.VSF:
					cValue = ((!isShellCsDesign) ? aResultElement.VSFProVSFMin : null);
					break;
				case eTrayRowInGrid.MinFlowPath:
					cValue = aResultElement.MinFlowPath;
					break;
				case eTrayRowInGrid.Stability:
					cValue = ((!isShellCsDesign) ? aResultElement.Stability : null);
					break;
				case eTrayRowInGrid.HFTSRatio:
					cValue = aResultElement.HF_PerTSRatioInPercent;
					break;
				case eTrayRowInGrid.SprayFactor:
					cValue = ((!isShellCsDesign) ? aResultElement.SprayFactor : null);
					break;
				case eTrayRowInGrid.Weeping:
					cValue = ((!isShellCsDesign) ? aResultElement.Weeping : null);
					break;
				}
			}
			if (cValue != null)
			{
				ToolTip1.SetToolTip(grdResTray, cValue.ToolTipInformation + ", " + cValue.MinMaxToolTipInformation);
			}
			else
			{
				ToolTip1.SetToolTip(grdResTray, string.Empty);
			}
		}

		private void hScrollCases_Change(int newScrollValue)
		{
			checked
			{
				mColouredColumnInGrid += _0024STATIC_0024hScrollCases_Change_002420118_0024oldValue - newScrollValue;
				_0024STATIC_0024hScrollCases_Change_002420118_0024oldValue = (short)newScrollValue;
				FillCases();
			}
		}

		private void HideColumns()
		{
			short num = 1;
			checked
			{
				do
				{
					GridViewAsFPSpread gridViewAsFPSpread = grdResTray;
					gridViewAsFPSpread.PushCurrentCell();
					gridViewAsFPSpread.WrapperCol = num;
					gridViewAsFPSpread.WrapperColHidden = true;
					((ctlTrayCaseParameter)trayCaseParameterArray[num]).Visible = false;
					gridViewAsFPSpread.PopCurrentCell();
					gridViewAsFPSpread = null;
					num = (short)unchecked(num + 1);
				}
				while (num <= 6);
			}
		}

		private void FillCases()
		{
			if (IsDisposed)
			{
				return;
			}
			bool isShellCsDesign = mTrayGeometry.IsShellCsDesign;
			HScrollBar hScrollBar = hScrollCases;
			hScrollBar.Minimum = 0;
			checked
			{
				hScrollBar.Maximum = mTrayCases.Count - 6 + hScrollBar.LargeChange - 1;
				hScrollBar.SmallChange = 1;
				short num = 6;
				hScrollBar.Maximum = hScrollBar.Maximum + num - hScrollBar.LargeChange;
				hScrollBar.Minimum = 0;
				hScrollBar.LargeChange = num;
				hScrollBar.Visible = hScrollBar.Maximum - hScrollBar.LargeChange + 1 > 0;
				hScrollBar.Value = Math.Max(hScrollBar.Minimum, hScrollBar.Value);
				hScrollBar.Value = Math.Min(hScrollBar.Maximum, hScrollBar.Value);
				hScrollBar = null;
				grdResTray.PushCurrentCell();
				short num2 = (short)(hScrollCases.Value + 1);
				short num3 = (short)Math.Min(6, mTrayCases.Count);
				for (short num4 = 1; num4 <= num3; num4 = (short)unchecked(num4 + 1))
				{
					ctlTrayCaseParameter ctlTrayCaseParameter2 = (ctlTrayCaseParameter)trayCaseParameterArray[num4];
					ctlTrayCaseParameter2.Init((CTrayCase)mTrayCases[num2], mErrorHandler);
					ctlTrayCaseParameter2.Visible = true;
					grdResTray.WrapperCol = num4;
					grdResTray.WrapperColHidden = false;
					CTrayResultElement cTrayResultElement = (CTrayResultElement)NewLateBinding.LateGet(mTrayCases[num2], null, "ResultElement", new object[0], null, null, null);
					num2 = (short)(num2 + 1);
					eTrayRowInGrid eTrayRowInGrid = eTrayRowInGrid.UsefulCapacity;
					do
					{
						unchecked
						{
							grdResTray.WrapperRow = (int)checked(eTrayRowInGrid - 1);
						}
						if (mTrayGeometry.IsBaffleTrayDesign)
						{
							switch (eTrayRowInGrid)
							{
							case eTrayRowInGrid.UsefulCapacity:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, null, isCalculated: true);
								break;
							case eTrayRowInGrid.Flood:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.Flood, isCalculated: true);
								break;
							case eTrayRowInGrid.Systemlimit:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.Systemlimit, isCalculated: true);
								break;
							case eTrayRowInGrid.Weirloading:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, null, isCalculated: true);
								break;
							case eTrayRowInGrid.DryDrop:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, null, isCalculated: true);
								break;
							case eTrayRowInGrid.PressureDrop:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.PressureDrop, isCalculated: true);
								break;
							case eTrayRowInGrid.FlowParameter:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.FlowParameter, isCalculated: true);
								break;
							case eTrayRowInGrid.DCFrothBkp:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, null, isCalculated: true);
								break;
							case eTrayRowInGrid.DCHeadLoss:
								if (Operators.CompareString(mTrayGeometry.TrayType.RawValue, "Dualflow", TextCompare: false) != 0)
								{
									mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.ClearLiquidHeight, isCalculated: true);
								}
								else
								{
									mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, null, isCalculated: true);
								}
								break;
							case eTrayRowInGrid.DCVelocityPercent:
								if (Operators.CompareString(mTrayGeometry.TrayType.RawValue, "Showerdeck", TextCompare: false) == 0)
								{
									mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.FractionThroughHoles, isCalculated: true);
								}
								else
								{
									mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, null, isCalculated: true);
								}
								break;
							case eTrayRowInGrid.DCVelocity:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, null, isCalculated: true);
								break;
							case eTrayRowInGrid.DCVelocityOld:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, null, isCalculated: true);
								break;
							case eTrayRowInGrid.VSF:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, null, isCalculated: true);
								break;
							case eTrayRowInGrid.MinFlowPath:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, null, isCalculated: true);
								break;
							case eTrayRowInGrid.Stability:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, null, isCalculated: true);
								break;
							case eTrayRowInGrid.HFTSRatio:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, null, isCalculated: true);
								break;
							case eTrayRowInGrid.SprayFactor:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, null, isCalculated: true);
								break;
							case eTrayRowInGrid.Weeping:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, null, isCalculated: true);
								break;
							}
						}
						else
						{
							switch (eTrayRowInGrid)
							{
							case eTrayRowInGrid.UsefulCapacity:
								if (isShellCsDesign)
								{
									CValue cValue = ValueFactory.CreatePercentValue(0.0, 0.0, 85.0);
									double val = Math.Max(cTrayResultElement.UsefulCapacity.get_RawValue(mdlSulcolGlobals.UnitType.US), cTrayResultElement.DCVelocityInPercent.get_RawValue(mdlSulcolGlobals.UnitType.US));
									val = Math.Max(val, cTrayResultElement.DCFrothBackupInPercent.get_RawValue(mdlSulcolGlobals.UnitType.US));
									val = Math.Max(val, cTrayResultElement.PercentChokingFlood.get_RawValue(mdlSulcolGlobals.UnitType.US));
									cValue.set_RawValue(mdlSulcolGlobals.UnitType.US, val);
									mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cValue, isCalculated: true);
								}
								else
								{
									mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.UsefulCapacity, isCalculated: true);
								}
								break;
							case eTrayRowInGrid.Flood:
								if (isShellCsDesign)
								{
									mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.UsefulCapacity, isCalculated: true);
								}
								else
								{
									mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.Flood, isCalculated: true);
								}
								break;
							case eTrayRowInGrid.Systemlimit:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.Systemlimit, isCalculated: true);
								break;
							case eTrayRowInGrid.Weirloading:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.WeirLoading, isCalculated: true);
								break;
							case eTrayRowInGrid.DryDrop:
								if (Operators.CompareString(mdlSulcolGlobals.Properties.get_Prop("DryDropUnit").Value, mdlSulcolGlobals.DryDropUnit.optDryTrayDpUnitMmIn.ToString(), TextCompare: false) == 0)
								{
									mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.DryDrop, isCalculated: true);
								}
								else
								{
									mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.DryDropHotLiquid, isCalculated: true);
								}
								break;
							case eTrayRowInGrid.PressureDrop:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.PressureDrop, isCalculated: true);
								break;
							case eTrayRowInGrid.FlowParameter:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.FlowParameter, isCalculated: true);
								break;
							case eTrayRowInGrid.DCFrothBkp:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.DCFrothBackupInPercent, isCalculated: true);
								break;
							case eTrayRowInGrid.DCHeadLoss:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.DCHeadLoss, isCalculated: true);
								break;
							case eTrayRowInGrid.DCVelocityPercent:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.DCVelocityInPercent, isCalculated: true);
								break;
							case eTrayRowInGrid.DCVelocity:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.DCVelocity, isCalculated: true);
								break;
							case eTrayRowInGrid.DCVelocityOld:
								if (isShellCsDesign)
								{
									mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, null, isCalculated: true);
								}
								else
								{
									mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.DCVelocityOldInPercent, isCalculated: true);
								}
								break;
							case eTrayRowInGrid.VSF:
								if (isShellCsDesign)
								{
									mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, null, isCalculated: true);
								}
								else
								{
									mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.VSFProVSFMin, isCalculated: true);
								}
								break;
							case eTrayRowInGrid.MinFlowPath:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.MinFlowPath, isCalculated: true);
								break;
							case eTrayRowInGrid.Stability:
								if (isShellCsDesign)
								{
									mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, null, isCalculated: true);
								}
								else
								{
									mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.Stability, isCalculated: true);
								}
								break;
							case eTrayRowInGrid.HFTSRatio:
								mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.HF_PerTSRatioInPercent, isCalculated: true);
								break;
							case eTrayRowInGrid.SprayFactor:
								if (isShellCsDesign)
								{
									mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, null, isCalculated: true);
								}
								else
								{
									mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.SprayFactor, isCalculated: true);
								}
								break;
							case eTrayRowInGrid.Weeping:
								if (isShellCsDesign)
								{
									mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, null, isCalculated: true);
								}
								else
								{
									mdlSulcolGlobals.ValueHandler.SetCellValue(grdResTray, num4, (short)eTrayRowInGrid, cTrayResultElement.Weeping, isCalculated: true);
								}
								break;
							}
						}
						eTrayRowInGrid++;
					}
					while (eTrayRowInGrid <= eTrayRowInGrid.Weeping);
				}
				for (short num4 = num2; num4 <= 6; num4 = (short)unchecked(num4 + 1))
				{
					GridViewAsFPSpread gridViewAsFPSpread = grdResTray;
					gridViewAsFPSpread.WrapperCol = num4;
					gridViewAsFPSpread.WrapperColHidden = true;
					((ctlTrayCaseParameter)trayCaseParameterArray[num4]).Visible = false;
					gridViewAsFPSpread = null;
				}
				SetGridBackgroundColor();
				GridViewAsFPSpread gridViewAsFPSpread2 = grdResTray;
				bool aVisible = gridViewAsFPSpread2.RowHeadersVisible;
				HeaderRowVisible(ref aVisible);
				gridViewAsFPSpread2.RowHeadersVisible = aVisible;
				grdResTray.PopCurrentCell();
				grdResTray.Refresh();
			}
		}

		private void FillRowHeader()
		{
			bool isShellCsDesign = mTrayGeometry.IsShellCsDesign;
			grdResTray.PushCurrentCell();
			grdResTray.WrapperCol = 0;
			CTrayResultElement cTrayResultElement = (CTrayResultElement)NewLateBinding.LateGet(mTrayCases[1], null, "ResultElement", new object[0], null, null, null);
			eTrayRowInGrid eTrayRowInGrid = eTrayRowInGrid.UsefulCapacity;
			do
			{
				grdResTray.WrapperRow = (int)eTrayRowInGrid;
				if (mTrayGeometry.IsBaffleTrayDesign)
				{
					switch (eTrayRowInGrid)
					{
					case eTrayRowInGrid.UsefulCapacity:
						grdResTray.Text = "";
						break;
					case eTrayRowInGrid.Flood:
						grdResTray.Text = cTrayResultElement.Flood.ToolTipInformation + " " + cTrayResultElement.Flood.Label;
						break;
					case eTrayRowInGrid.Systemlimit:
						grdResTray.Text = cTrayResultElement.Systemlimit.ToolTipInformation + " " + cTrayResultElement.Systemlimit.Label;
						break;
					case eTrayRowInGrid.Weirloading:
						grdResTray.Text = "";
						break;
					case eTrayRowInGrid.DryDrop:
						grdResTray.Text = "";
						break;
					case eTrayRowInGrid.PressureDrop:
						grdResTray.Text = cTrayResultElement.PressureDrop.ToolTipInformation + " " + cTrayResultElement.PressureDrop.Label;
						break;
					case eTrayRowInGrid.FlowParameter:
						grdResTray.Text = cTrayResultElement.FlowParameter.ToolTipInformation + " " + cTrayResultElement.FlowParameter.Label;
						break;
					case eTrayRowInGrid.DCFrothBkp:
						grdResTray.Text = "";
						break;
					case eTrayRowInGrid.DCHeadLoss:
						if (Operators.CompareString(mTrayGeometry.TrayType.RawValue, "Dualflow", TextCompare: false) != 0)
						{
							grdResTray.Text = cTrayResultElement.ClearLiquidHeight.ToolTipInformation + " " + cTrayResultElement.ClearLiquidHeight.Label;
						}
						else
						{
							grdResTray.Text = "";
						}
						break;
					case eTrayRowInGrid.DCVelocityPercent:
						if (Operators.CompareString(mTrayGeometry.TrayType.RawValue, "Showerdeck", TextCompare: false) == 0)
						{
							grdResTray.Text = cTrayResultElement.FractionThroughHoles.ToolTipInformation + " " + cTrayResultElement.FractionThroughHoles.Label;
						}
						else
						{
							grdResTray.Text = "";
						}
						break;
					case eTrayRowInGrid.DCVelocity:
						grdResTray.Text = "";
						break;
					case eTrayRowInGrid.DCVelocityOld:
						grdResTray.Text = "";
						break;
					case eTrayRowInGrid.VSF:
						grdResTray.Text = "";
						break;
					case eTrayRowInGrid.MinFlowPath:
						grdResTray.Text = "";
						break;
					case eTrayRowInGrid.Stability:
						grdResTray.Text = "";
						break;
					case eTrayRowInGrid.HFTSRatio:
						grdResTray.Text = "";
						break;
					case eTrayRowInGrid.SprayFactor:
						grdResTray.Text = "";
						break;
					case eTrayRowInGrid.Weeping:
						grdResTray.Text = "";
						break;
					}
				}
				else
				{
					switch (eTrayRowInGrid)
					{
					case eTrayRowInGrid.UsefulCapacity:
						grdResTray.Text = cTrayResultElement.UsefulCapacity.ToolTipInformation + " " + cTrayResultElement.UsefulCapacity.Label;
						break;
					case eTrayRowInGrid.Flood:
						grdResTray.Text = cTrayResultElement.Flood.ToolTipInformation + " " + cTrayResultElement.Flood.Label;
						break;
					case eTrayRowInGrid.Systemlimit:
						grdResTray.Text = cTrayResultElement.Systemlimit.ToolTipInformation + " " + cTrayResultElement.Systemlimit.Label;
						break;
					case eTrayRowInGrid.Weirloading:
						grdResTray.Text = cTrayResultElement.WeirLoading.ToolTipInformation + " " + cTrayResultElement.WeirLoading.Label;
						break;
					case eTrayRowInGrid.DryDrop:
						if (Operators.CompareString(mdlSulcolGlobals.Properties.get_Prop("DryDropUnit").Value, mdlSulcolGlobals.DryDropUnit.optDryTrayDpUnitMmIn.ToString(), TextCompare: false) == 0)
						{
							grdResTray.Text = cTrayResultElement.DryDrop.ToolTipInformation + " " + cTrayResultElement.DryDrop.Label;
						}
						else
						{
							grdResTray.Text = cTrayResultElement.DryDropHotLiquid.ToolTipInformation + " " + cTrayResultElement.DryDropHotLiquid.Label;
						}
						break;
					case eTrayRowInGrid.PressureDrop:
						grdResTray.Text = cTrayResultElement.PressureDrop.ToolTipInformation + " " + cTrayResultElement.PressureDrop.Label;
						break;
					case eTrayRowInGrid.FlowParameter:
						grdResTray.Text = cTrayResultElement.FlowParameter.ToolTipInformation + " " + cTrayResultElement.FlowParameter.Label;
						break;
					case eTrayRowInGrid.DCFrothBkp:
						grdResTray.Text = cTrayResultElement.DCFrothBackupInPercent.ToolTipInformation + " " + cTrayResultElement.DCFrothBackupInPercent.Label;
						break;
					case eTrayRowInGrid.DCHeadLoss:
						grdResTray.Text = cTrayResultElement.DCHeadLoss.ToolTipInformation + " " + cTrayResultElement.DCHeadLoss.Label;
						break;
					case eTrayRowInGrid.DCVelocityPercent:
						grdResTray.Text = cTrayResultElement.DCVelocityInPercent.ToolTipInformation + " " + cTrayResultElement.DCVelocityInPercent.Label;
						break;
					case eTrayRowInGrid.DCVelocity:
						grdResTray.Text = cTrayResultElement.DCVelocity.ToolTipInformation + " " + cTrayResultElement.DCVelocity.Label;
						break;
					case eTrayRowInGrid.DCVelocityOld:
						if (isShellCsDesign)
						{
							grdResTray.Text = "-";
						}
						else
						{
							grdResTray.Text = cTrayResultElement.DCVelocityOldInPercent.ToolTipInformation + " " + cTrayResultElement.DCVelocityOldInPercent.Label;
						}
						break;
					case eTrayRowInGrid.VSF:
						if (isShellCsDesign)
						{
							grdResTray.Text = "-";
						}
						else
						{
							grdResTray.Text = cTrayResultElement.VSFProVSFMin.ToolTipInformation + " " + cTrayResultElement.VSFProVSFMin.Label;
						}
						break;
					case eTrayRowInGrid.MinFlowPath:
						grdResTray.Text = cTrayResultElement.MinFlowPath.ToolTipInformation + " " + cTrayResultElement.MinFlowPath.Label;
						break;
					case eTrayRowInGrid.Stability:
						if (isShellCsDesign)
						{
							grdResTray.Text = "-";
						}
						else
						{
							grdResTray.Text = cTrayResultElement.Stability.ToolTipInformation + " " + cTrayResultElement.Stability.Label;
						}
						break;
					case eTrayRowInGrid.HFTSRatio:
						grdResTray.Text = cTrayResultElement.HF_PerTSRatioInPercent.ToolTipInformation + " " + cTrayResultElement.HF_PerTSRatioInPercent.Label;
						break;
					case eTrayRowInGrid.SprayFactor:
						if (isShellCsDesign)
						{
							grdResTray.Text = "-";
						}
						else
						{
							grdResTray.Text = cTrayResultElement.SprayFactor.ToolTipInformation + " " + cTrayResultElement.SprayFactor.Label;
						}
						break;
					case eTrayRowInGrid.Weeping:
						if (isShellCsDesign)
						{
							grdResTray.Text = "-";
						}
						else
						{
							grdResTray.Text = "Weeping " + cTrayResultElement.Weeping.Label;
						}
						break;
					}
				}
				eTrayRowInGrid = checked(eTrayRowInGrid + 1);
			}
			while (eTrayRowInGrid <= eTrayRowInGrid.Weeping);
			grdResTray.PopCurrentCell();
		}

		private void FillGrid()
		{
			grdResTray.PushCurrentCell();
			grdResTray.SuspendLayout();
			grdResTray.WrapperCol = 0;
			grdResTray.WrapperRow = 0;
			grdResTray.Text = "Parameters";
			FillRowHeader();
			FillCases();
			SetGridBackgroundColor();
			grdResTray.PopCurrentCell();
			grdResTray.ResumeLayout();
		}

		private void SetGridBackgroundColor()
		{
			GridViewAsFPSpread gridViewAsFPSpread = grdResTray;
			gridViewAsFPSpread.SuspendLayout();
			gridViewAsFPSpread.PushCurrentCell();
			int wrapperMaxCols = gridViewAsFPSpread.WrapperMaxCols;
			checked
			{
				for (int i = 1; i <= wrapperMaxCols; i++)
				{
					ctlTrayCaseParameter ctlTrayCaseParameter2 = (ctlTrayCaseParameter)trayCaseParameterArray[i];
					Color color = ((i != mColouredColumnInGrid) ? Color.FromArgb(255, 255, 192) : Color.FromArgb(192, 255, 255));
					ctlTrayCaseParameter2.SetBgColor(color);
					int wrapperMaxRows = gridViewAsFPSpread.WrapperMaxRows;
					for (int j = 1; j <= wrapperMaxRows; j++)
					{
						gridViewAsFPSpread.WrapperCol = i;
						gridViewAsFPSpread.WrapperRow = j;
						gridViewAsFPSpread.WrapperCellBackColor = color;
					}
				}
				gridViewAsFPSpread.PopCurrentCell();
				gridViewAsFPSpread.ResumeLayout();
				gridViewAsFPSpread = null;
			}
		}

		private void DoDisposing()
		{
			DisposeGuiValues();
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = trayCaseParameterArray.GetEnumerator();
				while (enumerator.MoveNext())
				{
					ctlTrayCaseParameter ctlTrayCaseParameter2 = (ctlTrayCaseParameter)enumerator.Current;
					ctlTrayCaseParameter2.Dispose();
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			trayCaseParameterArray.Clear();
			CtlTrayCaseParameter1 = null;
			CtlTrayCaseParameter2 = null;
			CtlTrayCaseParameter3 = null;
			CtlTrayCaseParameter4 = null;
			CtlTrayCaseParameter5 = null;
			CtlTrayCaseParameter6 = null;
			ClassExtensions.DisposeIfNotNothing(mErrorHandler);
			mErrorHandler = null;
			mDryDropUnitProperty = null;
		}

		private void DisposeGuiValues()
		{
			ClassExtensions.DisposeIfNotNothing(mGasFlowGui);
			mGasFlowGui = null;
			ClassExtensions.DisposeIfNotNothing(mLiquidFlowGui);
			mLiquidFlowGui = null;
		}

		private void mDryDropUnitProperty_Changed()
		{
			FillGrid();
		}

		private void hScrollCases_Scroll(object eventSender, ScrollEventArgs eventArgs)
		{
			ScrollEventType type = eventArgs.Type;
			if (type == ScrollEventType.EndScroll)
			{
				hScrollCases_Change(eventArgs.NewValue);
			}
		}

		public ctlTrayResult()
		{
			base.Disposed += ctlTrayResult_Disposed;
			_0024STATIC_0024grdResTray_MouseMoveEvent_002420211C1271_0024lastTime_0024Init = new StaticLocalInitFlag();
			InitializeComponent();
			trayCaseParameterArray = new Collection();
			trayCaseParameterArray.Add(CtlTrayCaseParameter1, "1");
			trayCaseParameterArray.Add(CtlTrayCaseParameter2, "2");
			trayCaseParameterArray.Add(CtlTrayCaseParameter3, "3");
			trayCaseParameterArray.Add(CtlTrayCaseParameter4, "4");
			trayCaseParameterArray.Add(CtlTrayCaseParameter5, "5");
			trayCaseParameterArray.Add(CtlTrayCaseParameter6, "6");
			if (!DesignMode)
			{
				mErrorHandler = mdlSulcolGlobals.NewErrorhandlerByUseDotNetErrorproviderStrategy(epError, epWarning);
				GridViewAsFPSpread gridViewAsFPSpread = grdResTray;
				gridViewAsFPSpread.WrapperRow = 15;
				gridViewAsFPSpread.WrapperRowHidden = true;
				gridViewAsFPSpread = null;
				GridViewAsFPSpread gridViewAsFPSpread2 = grdResTray;
				gridViewAsFPSpread2.WrapperRow = 18;
				gridViewAsFPSpread2.WrapperRowHidden = true;
				gridViewAsFPSpread2.WrapperRow = 16;
				gridViewAsFPSpread2.WrapperRowHidden = true;
				gridViewAsFPSpread2.WrapperRow = 12;
				gridViewAsFPSpread2.WrapperRowHidden = true;
				gridViewAsFPSpread2 = null;
				HideColumns();
				grdResTray.WrapperMaxRows = 18;
			}
		}

		private void ctlTrayResult_Disposed(object sender, EventArgs e)
		{
			DoDisposing();
		}
	}
}
