using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.Output;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class frmCapacityDiagram : Form
	{
		private IContainer components;

		[AccessedThroughProperty("txtSection")]
		private TextBox _txtSection;

		[AccessedThroughProperty("txtPlotPoints")]
		private TextBox _txtPlotPoints;

		[AccessedThroughProperty("txtPercent")]
		private TextBox _txtPercent;

		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		[AccessedThroughProperty("Frame3")]
		private GroupBox _Frame3;

		[AccessedThroughProperty("cboPackingType")]
		private ComboBox _cboPackingType;

		[AccessedThroughProperty("Check1")]
		private CheckBox _Check1;

		[AccessedThroughProperty("Frame2")]
		private GroupBox _Frame2;

		[AccessedThroughProperty("picDiagram")]
		private PictureBox _picDiagram;

		[AccessedThroughProperty("cmdPrint")]
		private Button _cmdPrint;

		[AccessedThroughProperty("optBtmFlow")]
		private RadioButton _optBtmFlow;

		[AccessedThroughProperty("optTopFlow")]
		private RadioButton _optTopFlow;

		[AccessedThroughProperty("Frame1")]
		private GroupBox _Frame1;

		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		private CSection mSection;

		private CCapacityDiagram mCapacityDiagram;

		private CUnitTypeModel mUnitTypeModel;

		private bool mInitializing;

		[SpecialName]
		private double _0024STATIC_0024redraw_log_chart_00242001_0024second_factor;

		[SpecialName]
		private short _0024STATIC_0024redraw_log_chart_00242001_0024nPoints;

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

		public virtual TextBox txtPlotPoints
		{
			get
			{
				return _txtPlotPoints;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtPlotPoints_Leave;
				KeyEventHandler value3 = txtPlotPoints_KeyDown;
				if (_txtPlotPoints != null)
				{
					_txtPlotPoints.Leave -= value2;
					_txtPlotPoints.KeyDown -= value3;
				}
				_txtPlotPoints = value;
				if (_txtPlotPoints != null)
				{
					_txtPlotPoints.Leave += value2;
					_txtPlotPoints.KeyDown += value3;
				}
			}
		}

		public virtual TextBox txtPercent
		{
			get
			{
				return _txtPercent;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtPercent_Leave;
				KeyEventHandler value3 = txtPercent_KeyDown;
				if (_txtPercent != null)
				{
					_txtPercent.Leave -= value2;
					_txtPercent.KeyDown -= value3;
				}
				_txtPercent = value;
				if (_txtPercent != null)
				{
					_txtPercent.Leave += value2;
					_txtPercent.KeyDown += value3;
				}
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

		public virtual GroupBox Frame3
		{
			get
			{
				return _Frame3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Frame3 = value;
			}
		}

		public virtual ComboBox cboPackingType
		{
			get
			{
				return _cboPackingType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cboPackingType_SelectedIndexChanged;
				if (_cboPackingType != null)
				{
					_cboPackingType.SelectedIndexChanged -= value2;
				}
				_cboPackingType = value;
				if (_cboPackingType != null)
				{
					_cboPackingType.SelectedIndexChanged += value2;
				}
			}
		}

		public virtual CheckBox Check1
		{
			get
			{
				return _Check1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = check1_CheckStateChanged;
				if (_Check1 != null)
				{
					_Check1.CheckStateChanged -= value2;
				}
				_Check1 = value;
				if (_Check1 != null)
				{
					_Check1.CheckStateChanged += value2;
				}
			}
		}

		public virtual GroupBox Frame2
		{
			get
			{
				return _Frame2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Frame2 = value;
			}
		}

		public virtual PictureBox picDiagram
		{
			get
			{
				return _picDiagram;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				PaintEventHandler value2 = picDiagram_Paint;
				if (_picDiagram != null)
				{
					_picDiagram.Paint -= value2;
				}
				_picDiagram = value;
				if (_picDiagram != null)
				{
					_picDiagram.Paint += value2;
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

		public virtual RadioButton optBtmFlow
		{
			get
			{
				return _optBtmFlow;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optBtmFlow_CheckedChanged;
				if (_optBtmFlow != null)
				{
					_optBtmFlow.CheckedChanged -= value2;
				}
				_optBtmFlow = value;
				if (_optBtmFlow != null)
				{
					_optBtmFlow.CheckedChanged += value2;
				}
			}
		}

		public virtual RadioButton optTopFlow
		{
			get
			{
				return _optTopFlow;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = optTopFlow_CheckedChanged;
				if (_optTopFlow != null)
				{
					_optTopFlow.CheckedChanged -= value2;
				}
				_optTopFlow = value;
				if (_optTopFlow != null)
				{
					_optTopFlow.CheckedChanged += value2;
				}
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

		public CSection section
		{
			set
			{
				mSection = value;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Forms.frmCapacityDiagram));
			this.Frame3 = new System.Windows.Forms.GroupBox();
			this.txtSection = new System.Windows.Forms.TextBox();
			this.txtPercent = new System.Windows.Forms.TextBox();
			this.Label1 = new System.Windows.Forms.Label();
			this.Label2 = new System.Windows.Forms.Label();
			this.Label3 = new System.Windows.Forms.Label();
			this.txtPlotPoints = new System.Windows.Forms.TextBox();
			this.Frame2 = new System.Windows.Forms.GroupBox();
			this.cboPackingType = new System.Windows.Forms.ComboBox();
			this.Check1 = new System.Windows.Forms.CheckBox();
			this.picDiagram = new System.Windows.Forms.PictureBox();
			this.cmdPrint = new System.Windows.Forms.Button();
			this.Frame1 = new System.Windows.Forms.GroupBox();
			this.optBtmFlow = new System.Windows.Forms.RadioButton();
			this.optTopFlow = new System.Windows.Forms.RadioButton();
			this.cmdClose = new System.Windows.Forms.Button();
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			this.Frame3.SuspendLayout();
			this.Frame2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picDiagram).BeginInit();
			this.Frame1.SuspendLayout();
			this.SuspendLayout();
			this.Frame3.BackColor = System.Drawing.SystemColors.Control;
			this.Frame3.Controls.Add(this.txtSection);
			this.Frame3.Controls.Add(this.txtPercent);
			this.Frame3.Controls.Add(this.Label1);
			this.Frame3.Controls.Add(this.Label2);
			this.Frame3.Controls.Add(this.Label3);
			this.Frame3.ForeColor = System.Drawing.SystemColors.ControlText;
			System.Drawing.Point point2 = (this.Frame3.Location = new System.Drawing.Point(3, 496));
			this.Frame3.Name = "Frame3";
			System.Windows.Forms.Padding padding2 = (this.Frame3.Padding = new System.Windows.Forms.Padding(0));
			this.Frame3.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.Frame3.Size = new System.Drawing.Size(193, 49));
			this.Frame3.TabIndex = 9;
			this.Frame3.TabStop = false;
			this.txtSection.AcceptsReturn = true;
			this.txtSection.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtSection.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtSection.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtSection.Location = new System.Drawing.Point(142, 18));
			this.txtSection.MaxLength = 0;
			this.txtSection.Name = "txtSection";
			this.txtSection.ReadOnly = true;
			this.txtSection.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtSection.Size = new System.Drawing.Size(41, 20));
			this.txtSection.TabIndex = 15;
			this.txtPercent.AcceptsReturn = true;
			this.txtPercent.BackColor = System.Drawing.SystemColors.Window;
			this.txtPercent.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtPercent.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtPercent.Location = new System.Drawing.Point(46, 18));
			this.txtPercent.MaxLength = 4;
			this.txtPercent.Name = "txtPercent";
			this.txtPercent.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtPercent.Size = new System.Drawing.Size(41, 20));
			this.txtPercent.TabIndex = 10;
			this.txtPercent.Text = "80";
			this.Label1.AutoSize = true;
			this.Label1.BackColor = System.Drawing.SystemColors.Control;
			this.Label1.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label1.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label1.Location = new System.Drawing.Point(205, 18));
			this.Label1.Name = "Label1";
			this.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label1.Size = new System.Drawing.Size(59, 13));
			this.Label1.TabIndex = 14;
			this.Label1.Text = "Plot points:";
			this.Label1.Visible = false;
			this.Label2.AutoSize = true;
			this.Label2.BackColor = System.Drawing.SystemColors.Control;
			this.Label2.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label2.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label2.Location = new System.Drawing.Point(94, 20));
			this.Label2.Name = "Label2";
			this.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label2.Size = new System.Drawing.Size(46, 13));
			this.Label2.TabIndex = 13;
			this.Label2.Text = "Section:";
			this.Label3.AutoSize = true;
			this.Label3.BackColor = System.Drawing.SystemColors.Control;
			this.Label3.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label3.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label3.Location = new System.Drawing.Point(6, 20));
			this.Label3.Name = "Label3";
			this.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label3.Size = new System.Drawing.Size(39, 13));
			this.Label3.TabIndex = 12;
			this.Label3.Text = "2nd %:";
			this.txtPlotPoints.AcceptsReturn = true;
			this.txtPlotPoints.BackColor = System.Drawing.SystemColors.Window;
			this.txtPlotPoints.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtPlotPoints.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtPlotPoints.Location = new System.Drawing.Point(7, 559));
			this.txtPlotPoints.MaxLength = 0;
			this.txtPlotPoints.Name = "txtPlotPoints";
			this.txtPlotPoints.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtPlotPoints.Size = new System.Drawing.Size(41, 20));
			this.txtPlotPoints.TabIndex = 11;
			this.txtPlotPoints.Text = "20";
			this.txtPlotPoints.Visible = false;
			this.Frame2.BackColor = System.Drawing.SystemColors.Control;
			this.Frame2.Controls.Add(this.cboPackingType);
			this.Frame2.Controls.Add(this.Check1);
			this.Frame2.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Frame2.Location = new System.Drawing.Point(194, 496));
			this.Frame2.Name = "Frame2";
			padding2 = (this.Frame2.Padding = new System.Windows.Forms.Padding(0));
			this.Frame2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Frame2.Size = new System.Drawing.Size(271, 49));
			this.Frame2.TabIndex = 6;
			this.Frame2.TabStop = false;
			this.cboPackingType.BackColor = System.Drawing.SystemColors.Window;
			this.cboPackingType.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboPackingType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboPackingType.Enabled = false;
			this.cboPackingType.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboPackingType.Location = new System.Drawing.Point(157, 16));
			this.cboPackingType.Name = "cboPackingType";
			this.cboPackingType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboPackingType.Size = new System.Drawing.Size(103, 21));
			this.cboPackingType.Sorted = true;
			this.cboPackingType.TabIndex = 8;
			this.Check1.AutoSize = true;
			this.Check1.BackColor = System.Drawing.SystemColors.Control;
			this.Check1.Cursor = System.Windows.Forms.Cursors.Default;
			this.Check1.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Check1.Location = new System.Drawing.Point(9, 18));
			this.Check1.Name = "Check1";
			this.Check1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Check1.Size = new System.Drawing.Size(143, 17));
			this.Check1.TabIndex = 7;
			this.Check1.Text = "Show addtional packing:";
			this.Check1.UseVisualStyleBackColor = false;
			this.picDiagram.BackColor = System.Drawing.Color.White;
			this.picDiagram.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.picDiagram.Cursor = System.Windows.Forms.Cursors.Default;
			this.picDiagram.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.picDiagram.Location = new System.Drawing.Point(0, 1));
			this.picDiagram.Name = "picDiagram";
			this.picDiagram.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.picDiagram.Size = new System.Drawing.Size(615, 484));
			this.picDiagram.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
			this.picDiagram.TabIndex = 5;
			this.picDiagram.TabStop = false;
			this.cmdPrint.BackColor = System.Drawing.SystemColors.Control;
			this.cmdPrint.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdPrint.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdPrint.Location = new System.Drawing.Point(456, 554));
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdPrint.Size = new System.Drawing.Size(73, 25));
			this.cmdPrint.TabIndex = 0;
			this.cmdPrint.Text = "Print";
			this.cmdPrint.UseVisualStyleBackColor = false;
			this.Frame1.BackColor = System.Drawing.SystemColors.Control;
			this.Frame1.Controls.Add(this.optBtmFlow);
			this.Frame1.Controls.Add(this.optTopFlow);
			this.Frame1.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Frame1.Location = new System.Drawing.Point(463, 496));
			this.Frame1.Name = "Frame1";
			padding2 = (this.Frame1.Padding = new System.Windows.Forms.Padding(0));
			this.Frame1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Frame1.Size = new System.Drawing.Size(153, 49));
			this.Frame1.TabIndex = 4;
			this.Frame1.TabStop = false;
			this.Frame1.Text = "Flow";
			this.optBtmFlow.AutoSize = true;
			this.optBtmFlow.BackColor = System.Drawing.SystemColors.Control;
			this.optBtmFlow.Cursor = System.Windows.Forms.Cursors.Default;
			this.optBtmFlow.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optBtmFlow.Location = new System.Drawing.Point(66, 18));
			this.optBtmFlow.Name = "optBtmFlow";
			this.optBtmFlow.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optBtmFlow.Size = new System.Drawing.Size(58, 17));
			this.optBtmFlow.TabIndex = 3;
			this.optBtmFlow.TabStop = true;
			this.optBtmFlow.Text = "Bottom";
			this.optBtmFlow.UseVisualStyleBackColor = false;
			this.optTopFlow.AutoSize = true;
			this.optTopFlow.BackColor = System.Drawing.SystemColors.Control;
			this.optTopFlow.Checked = true;
			this.optTopFlow.Cursor = System.Windows.Forms.Cursors.Default;
			this.optTopFlow.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.optTopFlow.Location = new System.Drawing.Point(16, 18));
			this.optTopFlow.Name = "optTopFlow";
			this.optTopFlow.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.optTopFlow.Size = new System.Drawing.Size(44, 17));
			this.optTopFlow.TabIndex = 2;
			this.optTopFlow.TabStop = true;
			this.optTopFlow.Text = "Top";
			this.optTopFlow.UseVisualStyleBackColor = false;
			this.cmdClose.BackColor = System.Drawing.SystemColors.Control;
			this.cmdClose.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.cmdClose.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdClose.Location = new System.Drawing.Point(536, 554));
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdClose.Size = new System.Drawing.Size(73, 25));
			this.cmdClose.TabIndex = 1;
			this.cmdClose.Text = "Close";
			this.cmdClose.UseVisualStyleBackColor = false;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			this.CancelButton = this.cmdClose;
			size2 = (this.ClientSize = new System.Drawing.Size(617, 591));
			this.Controls.Add(this.Frame3);
			this.Controls.Add(this.txtPlotPoints);
			this.Controls.Add(this.Frame2);
			this.Controls.Add(this.picDiagram);
			this.Controls.Add(this.cmdPrint);
			this.Controls.Add(this.Frame1);
			this.Controls.Add(this.cmdClose);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.HelpProvider.SetHelpKeyword(this, "Capacity Diagram");
			this.HelpProvider.SetHelpNavigator(this, System.Windows.Forms.HelpNavigator.KeywordIndex);
			this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			point2 = (this.Location = new System.Drawing.Point(162, 146));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmCapacityDiagram";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.HelpProvider.SetShowHelp(this, true);
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Capacity Diagram";
			this.Frame3.ResumeLayout(false);
			this.Frame3.PerformLayout();
			this.Frame2.ResumeLayout(false);
			this.Frame2.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.picDiagram).EndInit();
			this.Frame1.ResumeLayout(false);
			this.Frame1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		public frmCapacityDiagram()
		{
			base.Shown += frmCapacityDiagram_Shown;
			base.FormClosing += frmCapacityDiagram_FormClosing;
			base.FormClosed += frmCapacityDiagram_FormClosed;
			mInitializing = true;
			mInitializing = true;
			InitializeComponent();
			MdiParent = FormAccess.FormMain();
			HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
			mCapacityDiagram = new CCapacityDiagram();
			mUnitTypeModel = mdlSulcolGlobals.UnitTypeModel;
			mUnitTypeModel.UnitTypeChanged += mUnitTypeModel_UnitTypeChanged;
			mCapacityDiagram.XAxisLabel = "Flow parameter";
			optTopFlow.Checked = true;
			optBtmFlow.Checked = false;
			mInitializing = false;
		}

		internal new void Show()
		{
			mdlSulcolGlobals.Properties.ReadFormPosition(this);
			base.Show();
		}

		private void calcDecXLimits(double FPAT, double FPAB, ref short xl, ref short xd)
		{
			double num = Math.Abs(Conversion.Int(Math.Log10(FPAT)) - Conversion.Int(Math.Log10(FPAB)));
			checked
			{
				if (num == 0.0)
				{
					xl = (short)Math.Round(Conversion.Int(Math.Log10(FPAT)) - 1.0);
					xd = 2;
				}
				else if (num == 1.0)
				{
					if (FPAT > FPAB)
					{
						xl = (short)Math.Round(Conversion.Int(Math.Log10(FPAB)));
					}
					else
					{
						xl = (short)Math.Round(Conversion.Int(Math.Log10(FPAT)));
					}
					xd = 2;
				}
				else
				{
					if (FPAT > FPAB)
					{
						xl = (short)Math.Round(Conversion.Int(Math.Log10(FPAB)) - 1.0);
					}
					else
					{
						xl = (short)Math.Round(Conversion.Int(Math.Log10(FPAT)) - 1.0);
					}
					xd = 2;
				}
			}
		}

		private void drawToPict(Graphics aGraphics = null)
		{
			redraw_log_chart();
			mCapacityDiagram.Canvas = (Graphics)Interaction.IIf(aGraphics == null, picDiagram.CreateGraphics(), aGraphics);
			checked
			{
				mCapacityDiagram.positionPlot((short)picDiagram.ClientRectangle.Width, (short)picDiagram.ClientRectangle.Height, 0, 0, (short)picDiagram.ClientRectangle.Width, (short)picDiagram.ClientRectangle.Height);
				mCapacityDiagram.clearCanvas();
				setPrintPenWidths();
				setPrintFontSizes();
				mCapacityDiagram.Refresh();
				if (aGraphics == null)
				{
					mCapacityDiagram.Canvas.Dispose();
					mCapacityDiagram.Canvas = null;
				}
			}
		}

		private void setPrintPenWidths()
		{
			mCapacityDiagram.setPenWidths(1, 1, 3);
		}

		private void redraw_log_chart()
		{
			CPackingResult calculatedResult = mSection.CalculatedResult;
			CPackingGeometry cPackingGeometry = (CPackingGeometry)mSection.GeometryData;
			double num = ((mdlSulcolGlobals.UnitTypeModel.unitType != mdlSulcolGlobals.UnitType.US) ? 1.0 : 3.28084);
			Cursor.Current = Cursors.WaitCursor;
			if (Versioned.IsNumeric(txtPercent.Text))
			{
				_0024STATIC_0024redraw_log_chart_00242001_0024second_factor = Conversions.ToDouble(txtPercent.Text) / 100.0;
			}
			else
			{
				txtPlotPoints.Text = Conversions.ToString(_0024STATIC_0024redraw_log_chart_00242001_0024second_factor);
			}
			CFluidElement cFluidElement = mSection.fluidData.get_Alignment(CSection.eAlignment.eaTop);
			double fPAT = cFluidElement.FlowL.SI / cFluidElement.FlowG.SI * Math.Sqrt(cFluidElement.RhoG.SI / cFluidElement.RhoL.SI);
			cFluidElement = null;
			CFluidElement cFluidElement2 = mSection.fluidData.get_Alignment(CSection.eAlignment.eaTop);
			double num2 = calculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).FFactor.SI / Math.Sqrt(cFluidElement2.RhoL.SI - cFluidElement2.RhoG.SI) * num;
			cFluidElement2 = null;
			CFluidElement cFluidElement3 = mSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom);
			double fPAB = cFluidElement3.FlowL.SI / cFluidElement3.FlowG.SI * Math.Sqrt(cFluidElement3.RhoG.SI / cFluidElement3.RhoL.SI);
			cFluidElement3 = null;
			CFluidElement cFluidElement4 = mSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom);
			double num3 = calculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).FFactor.SI / Math.Sqrt(cFluidElement4.RhoL.SI - cFluidElement4.RhoG.SI) * num;
			cFluidElement4 = null;
			short xl = default(short);
			short xd = default(short);
			calcDecXLimits(fPAT, fPAB, ref xl, ref xd);
			mCapacityDiagram.SetRange(xd, 2, xl, -2.0);
			CFluidElement aFluidElement;
			if (optTopFlow.Checked)
			{
				CFluidResultElement cFluidResultElement = calculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop);
				aFluidElement = mSection.fluidData.get_Alignment(CSection.eAlignment.eaTop);
			}
			else
			{
				CFluidResultElement cFluidResultElement = calculatedResult.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom);
				aFluidElement = mSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom);
			}
			if (Versioned.IsNumeric(txtPlotPoints.Text))
			{
				_0024STATIC_0024redraw_log_chart_00242001_0024nPoints = Conversions.ToShort(txtPlotPoints.Text);
				if (_0024STATIC_0024redraw_log_chart_00242001_0024nPoints < 2)
				{
					_0024STATIC_0024redraw_log_chart_00242001_0024nPoints = 2;
					txtPlotPoints.Text = Conversions.ToString((int)_0024STATIC_0024redraw_log_chart_00242001_0024nPoints);
				}
			}
			else
			{
				txtPlotPoints.Text = Conversions.ToString((int)_0024STATIC_0024redraw_log_chart_00242001_0024nPoints);
			}
			PackingType packingType = mdlPackingCalc.Packtxt2PackObject(Strings.Trim(cPackingGeometry.PackingType.RawValue));
			double aSheetThickness = 0.0;
			double aDiameterM = cPackingGeometry.Diameter.SI / 1000.0;
			bool flag;
			PackingType packingType2;
			if (Check1.Checked)
			{
				short num4 = mdlPackingCalc.Packtxt2index(cboPackingType.Text.Trim());
				if (num4 != packingType.Index && num4 > -1)
				{
					flag = true;
					packingType2 = mdlPackingCalc.packingTypes[num4];
				}
				else
				{
					flag = false;
					packingType2 = packingType;
				}
			}
			else
			{
				flag = false;
				packingType2 = packingType;
			}
			if (flag)
			{
				mCapacityDiagram.initData(6);
			}
			else
			{
				mCapacityDiagram.initData(4);
			}
			mCapacityDiagram.setDingBat(4, eDingbatShape.Square);
			mCapacityDiagram.assignColor(1, Color.Blue);
			mCapacityDiagram.assignColor(2, Color.LightGreen);
			mCapacityDiagram.assignColor(3, Color.Olive);
			mCapacityDiagram.assignColor(4, Color.Red);
			if (flag)
			{
				mCapacityDiagram.assignColor(5, Color.DarkGray);
				mCapacityDiagram.assignColor(6, Color.Violet);
			}
			PackingType packingType3 = packingType;
			mCapacityDiagram.setLegend(1, "100 % " + packingType3.TypeName);
			mCapacityDiagram.setLegend(2, Strings.Trim(txtPercent.Text) + " % " + packingType3.TypeName);
			mCapacityDiagram.setLegend(3, "actual top");
			mCapacityDiagram.setLegend(4, "actual btm");
			if (flag)
			{
				mCapacityDiagram.setLegend(5, "100 % " + packingType2.TypeName);
				mCapacityDiagram.setLegend(6, Strings.Trim(txtPercent.Text) + " % " + packingType2.TypeName);
			}
			packingType3 = null;
			short thisSet = 3;
			mCapacityDiagram.addPoint(fPAT, num2, thisSet);
			thisSet = 4;
			mCapacityDiagram.addPoint(fPAB, num3, thisSet);
			checked
			{
				double[] array = new double[_0024STATIC_0024redraw_log_chart_00242001_0024nPoints + 1 + 1];
				double[] array2 = new double[_0024STATIC_0024redraw_log_chart_00242001_0024nPoints + 1 + 1];
				short num5 = _0024STATIC_0024redraw_log_chart_00242001_0024nPoints;
				for (short num6 = 0; num6 <= num5; num6 = (short)unchecked(num6 + 1))
				{
					array2[num6] = mCapacityDiagram.xforP(1.0 / (double)(_0024STATIC_0024redraw_log_chart_00242001_0024nPoints - 1) * (double)(num6 - 1));
					array[num6] = fpCG(packingType, aSheetThickness, aDiameterM, array2[num6], aFluidElement) * num;
				}
				thisSet = 1;
				short num7 = _0024STATIC_0024redraw_log_chart_00242001_0024nPoints;
				for (short num6 = 0; num6 <= num7; num6 = (short)unchecked(num6 + 1))
				{
					mCapacityDiagram.addPoint(array2[num6], array[num6], thisSet);
				}
				thisSet = 2;
				short num8 = _0024STATIC_0024redraw_log_chart_00242001_0024nPoints;
				for (short num6 = 0; num6 <= num8; num6 = (short)unchecked(num6 + 1))
				{
					mCapacityDiagram.addPoint(array2[num6], array[num6] * _0024STATIC_0024redraw_log_chart_00242001_0024second_factor, thisSet);
				}
				if (flag)
				{
					short num9 = _0024STATIC_0024redraw_log_chart_00242001_0024nPoints;
					for (short num6 = 0; num6 <= num9; num6 = (short)unchecked(num6 + 1))
					{
						array[num6] = fpCG(packingType2, aSheetThickness, aDiameterM, array2[num6], aFluidElement) * num;
					}
					thisSet = 5;
					short num10 = _0024STATIC_0024redraw_log_chart_00242001_0024nPoints;
					for (short num6 = 0; num6 <= num10; num6 = (short)unchecked(num6 + 1))
					{
						mCapacityDiagram.addPoint(array2[num6], array[num6], thisSet);
					}
					thisSet = 6;
					short num11 = _0024STATIC_0024redraw_log_chart_00242001_0024nPoints;
					for (short num6 = 0; num6 <= num11; num6 = (short)unchecked(num6 + 1))
					{
						mCapacityDiagram.addPoint(array2[num6], array[num6] * _0024STATIC_0024redraw_log_chart_00242001_0024second_factor, thisSet);
					}
				}
				Cursor.Current = Cursors.Default;
			}
		}

		private double fpCG(PackingType aPackingType, double aSheetThickness, double aDiameterM, double fp, CFluidElement aFluidElement)
		{
			string typeName = aPackingType.TypeName;
			double num = aPackingType.CorrFactorSigmaVisc(aFluidElement.Sigma.SI, aFluidElement.EtaL.SI, aFluidElement.FlowL.SI, aFluidElement.RhoL.SI, aDiameterM);
			double num2 = 1.0;
			if (aDiameterM < 1.0 && !aPackingType.IsRing)
			{
				switch (typeName)
				{
				default:
				{
					double num3 = 2.0 / aPackingType.A0;
					double num4 = 1.0 / num3;
					double num5 = 4.0 * (1.0 - 2.0 / num4) / num4;
					double num6 = aDiameterM / num3;
					double num7 = 4.0 * (1.0 - 2.0 / num6) / num6;
					num2 = (1.0 - 0.88 * num7) / (1.0 - 0.88 * num5);
					break;
				}
				case "R6M":
				case "R9M":
				case "RS4M":
					break;
				}
			}
			double num8 = num * aPackingType.get_C1((short)1) / (1.0 + aPackingType.get_C0((short)1) * Math.Sqrt(fp));
			double num9 = num * aPackingType.get_C1((short)2) / (1.0 + aPackingType.get_C0((short)2) * Math.Sqrt(fp));
			if (num9 > num8)
			{
				num8 = num9;
			}
			string left = typeName;
			if (Operators.CompareString(left, "M252.Y", TextCompare: false) == 0)
			{
				num9 = num * 0.37 / (1.0 + 0.8 * Math.Sqrt(fp));
			}
			else if (Operators.CompareString(left, "M202.Y", TextCompare: false) == 0)
			{
				num9 = num * 0.397 / (1.0 + 0.815 * Math.Sqrt(fp));
			}
			if (num9 > num8)
			{
				num8 = num9;
			}
			return Math.Pow(num8, 2.0) * aPackingType.A1(aSheetThickness) * num2;
		}

		private void setPrintFontSizes()
		{
			mCapacityDiagram.setFontSizes(11, 10, 10);
		}

		private void cmdClose_Click(object eventSender, EventArgs eventArgs)
		{
			Close();
		}

		private void cmdPrint_Click(object eventSender, EventArgs eventArgs)
		{
			if (!mdlSupport.ArePrinterInstalled())
			{
				mdlSulcolGlobals.ShowNoPrinterError();
				return;
			}
			CCapacityDiagramSheet cCapacityDiagramSheet = new CCapacityDiagramSheet();
			cCapacityDiagramSheet.section = mSection;
			Image image = new Bitmap(picDiagram.Width, picDiagram.Height);
			Graphics graphics = Graphics.FromImage(image);
			DrawGraph(graphics);
			cCapacityDiagramSheet.Picture = image;
			graphics.Dispose();
			graphics = null;
			FormAccess.FormExportRTF().Visible = false;
			FormAccess.FormExportRTF().PrintSheet(cCapacityDiagramSheet);
			CFormsFactory.Instance.Remove("frmExportRTF");
			Cursor.Current = Cursors.Default;
		}

		public void DrawGraph(Graphics aGraphics = null)
		{
			txtSection.Text = Conversions.ToString(mSection.SectionNumber);
			if (mdlSulcolGlobals.UnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
			{
				mCapacityDiagram.YAxisLabel = "cG [ft/s]";
			}
			else
			{
				mCapacityDiagram.YAxisLabel = "cG [m/s]";
			}
			drawToPict(aGraphics);
		}

		private void frmCapacityDiagram_FormClosing(object eventSender, FormClosingEventArgs eventArgs)
		{
			if (eventArgs.CloseReason == CloseReason.MdiFormClosing)
			{
				eventArgs.Cancel = true;
				return;
			}
			mdlSulcolGlobals.Properties.StoreFormSizeAndPosition(this);
			mUnitTypeModel.UnitTypeChanged -= mUnitTypeModel_UnitTypeChanged;
			mUnitTypeModel = null;
		}

		private void mUnitTypeModel_UnitTypeChanged(mdlSulcolGlobals.UnitType aNewUnitType)
		{
			DrawGraph();
		}

		private void optBtmFlow_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (Conversions.ToBoolean(NewLateBinding.LateGet(eventSender, null, "Checked", new object[0], null, null, null)) && !mInitializing)
			{
				DrawGraph();
			}
		}

		private void check1_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				cboPackingType.Enabled = Check1.Checked;
				DrawGraph();
			}
		}

		private void frmCapacityDiagram_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
			mCapacityDiagram = null;
			mSection = null;
		}

		private void cboPackingType_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				DrawGraph();
			}
		}

		private void optTopFlow_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (Conversions.ToBoolean(NewLateBinding.LateGet(eventSender, null, "Checked", new object[0], null, null, null)) && !mInitializing)
			{
				DrawGraph();
			}
		}

		private void fill_packList(ComboBox liste)
		{
			if (Operators.CompareString(Interaction.Command(), "UOP", TextCompare: false) == 0)
			{
				mdlPackingCalc.packingTypes[39].Active = true;
			}
			foreach (KeyValuePair<int, PackingType> packingType in mdlPackingCalc.packingTypes)
			{
				if (packingType.Value.Active)
				{
					liste.Items.Add(packingType.Value.TypeName);
				}
			}
			liste.SelectedItem = mSection.PackingGeometryData.PackingType.RawValue;
		}

		private void txtPercent_KeyDown(object eventSender, KeyEventArgs eventArgs)
		{
			if (eventArgs.KeyCode == Keys.Return)
			{
				SendKeys.Send("{tab}");
			}
		}

		private void txtPercent_Leave(object eventSender, EventArgs eventArgs)
		{
			DrawGraph();
		}

		private void txtPlotPoints_KeyDown(object eventSender, KeyEventArgs eventArgs)
		{
			if (eventArgs.KeyCode == Keys.Return)
			{
				SendKeys.Send("{tab}");
			}
		}

		private void txtPlotPoints_Leave(object eventSender, EventArgs eventArgs)
		{
			DrawGraph();
		}

		private void frmCapacityDiagram_Shown(object sender, EventArgs e)
		{
			fill_packList(cboPackingType);
		}

		private void picDiagram_Paint(object sender, PaintEventArgs e)
		{
			DrawGraph(e.Graphics);
		}
	}
}
