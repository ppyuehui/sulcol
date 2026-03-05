using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Sulzer.Sultech
{
	[DesignerGenerated]
	public class dlgBaffleDefaults : Form
	{
		private IContainer components;

		[AccessedThroughProperty("chkPasses")]
		private CheckBox _chkPasses;

		[AccessedThroughProperty("lblOverlap")]
		private Label _lblOverlap;

		[AccessedThroughProperty("lblOverlapUnit")]
		private Label _lblOverlapUnit;

		[AccessedThroughProperty("cmdCancel")]
		private Button _cmdCancel;

		[AccessedThroughProperty("cmdOK")]
		private Button _cmdOK;

		[AccessedThroughProperty("txtOverlap")]
		private NumericUpDown _txtOverlap;

		internal virtual CheckBox chkPasses
		{
			get
			{
				return _chkPasses;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkPasses = value;
			}
		}

		internal virtual Label lblOverlap
		{
			get
			{
				return _lblOverlap;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblOverlap = value;
			}
		}

		internal virtual Label lblOverlapUnit
		{
			get
			{
				return _lblOverlapUnit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblOverlapUnit = value;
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
				_cmdCancel = value;
			}
		}

		internal virtual Button cmdOK
		{
			get
			{
				return _cmdOK;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cmdOK = value;
			}
		}

		internal virtual NumericUpDown txtOverlap
		{
			get
			{
				return _txtOverlap;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtOverlap = value;
			}
		}

		public dlgBaffleDefaults()
		{
			InitializeComponent();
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
			this.chkPasses = new System.Windows.Forms.CheckBox();
			this.lblOverlap = new System.Windows.Forms.Label();
			this.lblOverlapUnit = new System.Windows.Forms.Label();
			this.cmdCancel = new System.Windows.Forms.Button();
			this.cmdOK = new System.Windows.Forms.Button();
			this.txtOverlap = new System.Windows.Forms.NumericUpDown();
			((System.ComponentModel.ISupportInitialize)this.txtOverlap).BeginInit();
			this.SuspendLayout();
			this.chkPasses.AutoSize = true;
			this.chkPasses.Checked = true;
			this.chkPasses.CheckState = System.Windows.Forms.CheckState.Checked;
			System.Drawing.Point point2 = (this.chkPasses.Location = new System.Drawing.Point(13, 13));
			this.chkPasses.Name = "chkPasses";
			System.Drawing.Size size2 = (this.chkPasses.Size = new System.Drawing.Size(137, 17));
			this.chkPasses.TabIndex = 0;
			this.chkPasses.Text = "Keep number of passes";
			this.chkPasses.UseVisualStyleBackColor = true;
			this.lblOverlap.AutoSize = true;
			point2 = (this.lblOverlap.Location = new System.Drawing.Point(13, 37));
			this.lblOverlap.Name = "lblOverlap";
			size2 = (this.lblOverlap.Size = new System.Drawing.Size(93, 13));
			this.lblOverlap.TabIndex = 1;
			this.lblOverlap.Text = "Overlap of baffles:";
			this.lblOverlapUnit.AutoSize = true;
			point2 = (this.lblOverlapUnit.Location = new System.Drawing.Point(92, 63));
			this.lblOverlapUnit.Name = "lblOverlapUnit";
			size2 = (this.lblOverlapUnit.Size = new System.Drawing.Size(23, 13));
			this.lblOverlapUnit.TabIndex = 3;
			this.lblOverlapUnit.Text = "mm";
			this.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			point2 = (this.cmdCancel.Location = new System.Drawing.Point(186, 61));
			this.cmdCancel.Name = "cmdCancel";
			size2 = (this.cmdCancel.Size = new System.Drawing.Size(57, 23));
			this.cmdCancel.TabIndex = 5;
			this.cmdCancel.Text = "Cancel";
			this.cmdCancel.UseVisualStyleBackColor = true;
			this.cmdOK.DialogResult = System.Windows.Forms.DialogResult.OK;
			point2 = (this.cmdOK.Location = new System.Drawing.Point(123, 61));
			this.cmdOK.Name = "cmdOK";
			size2 = (this.cmdOK.Size = new System.Drawing.Size(57, 23));
			this.cmdOK.TabIndex = 4;
			this.cmdOK.Text = "OK";
			this.cmdOK.UseVisualStyleBackColor = true;
			this.txtOverlap.DecimalPlaces = 2;
			point2 = (this.txtOverlap.Location = new System.Drawing.Point(12, 61));
			decimal num2 = (this.txtOverlap.Maximum = new decimal(new int[4] { 10000, 0, 0, 0 }));
			this.txtOverlap.Name = "txtOverlap";
			size2 = (this.txtOverlap.Size = new System.Drawing.Size(74, 20));
			this.txtOverlap.TabIndex = 2;
			num2 = (this.txtOverlap.Value = new decimal(new int[4] { 100, 0, 0, 0 }));
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.CancelButton = this.cmdCancel;
			size2 = (this.ClientSize = new System.Drawing.Size(254, 98));
			this.ControlBox = false;
			this.Controls.Add(this.txtOverlap);
			this.Controls.Add(this.cmdOK);
			this.Controls.Add(this.cmdCancel);
			this.Controls.Add(this.lblOverlapUnit);
			this.Controls.Add(this.lblOverlap);
			this.Controls.Add(this.chkPasses);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			size2 = (this.MinimumSize = new System.Drawing.Size(260, 130));
			this.Name = "dlgBaffleDefaults";
			this.ShowIcon = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Set baffle tray defaults";
			((System.ComponentModel.ISupportInitialize)this.txtOverlap).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
	}
}
