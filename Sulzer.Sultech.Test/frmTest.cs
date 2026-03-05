using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.Compatibility.VB6;
using Microsoft.VisualBasic.CompilerServices;

namespace Sulzer.Sultech.Test
{
	[DesignerGenerated]
	public class frmTest : Form
	{
		private IContainer components;

		[AccessedThroughProperty("drive")]
		private DriveListBox _drive;

		[AccessedThroughProperty("dirListBox")]
		private DirListBox _dirListBox;

		[AccessedThroughProperty("cmdSketchTest")]
		private Button _cmdSketchTest;

		public OpenFileDialog dlgOpen;

		[AccessedThroughProperty("cmdImportTest")]
		private Button _cmdImportTest;

		[AccessedThroughProperty("cmdAbblicationTest")]
		private Button _cmdAbblicationTest;

		[AccessedThroughProperty("lblState")]
		private Label _lblState;

		public virtual DriveListBox drive
		{
			get
			{
				return _drive;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = drive_SelectedIndexChanged;
				if (_drive != null)
				{
					_drive.SelectedIndexChanged -= value2;
				}
				_drive = value;
				if (_drive != null)
				{
					_drive.SelectedIndexChanged += value2;
				}
			}
		}

		public virtual DirListBox dirListBox
		{
			get
			{
				return _dirListBox;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_dirListBox = value;
			}
		}

		public virtual Button cmdSketchTest
		{
			get
			{
				return _cmdSketchTest;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdSketchTest_Click;
				if (_cmdSketchTest != null)
				{
					_cmdSketchTest.Click -= value2;
				}
				_cmdSketchTest = value;
				if (_cmdSketchTest != null)
				{
					_cmdSketchTest.Click += value2;
				}
			}
		}

		public virtual Button cmdImportTest
		{
			get
			{
				return _cmdImportTest;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdImportTest_Click;
				if (_cmdImportTest != null)
				{
					_cmdImportTest.Click -= value2;
				}
				_cmdImportTest = value;
				if (_cmdImportTest != null)
				{
					_cmdImportTest.Click += value2;
				}
			}
		}

		public virtual Button cmdAbblicationTest
		{
			get
			{
				return _cmdAbblicationTest;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdAbblicationTest_Click;
				if (_cmdAbblicationTest != null)
				{
					_cmdAbblicationTest.Click -= value2;
				}
				_cmdAbblicationTest = value;
				if (_cmdAbblicationTest != null)
				{
					_cmdAbblicationTest.Click += value2;
				}
			}
		}

		public virtual Label lblState
		{
			get
			{
				return _lblState;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblState = value;
			}
		}

		[DebuggerNonUserCode]
		public frmTest()
		{
			InitializeComponent();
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
			this.drive = new Microsoft.VisualBasic.Compatibility.VB6.DriveListBox();
			this.dirListBox = new Microsoft.VisualBasic.Compatibility.VB6.DirListBox();
			this.cmdSketchTest = new System.Windows.Forms.Button();
			this.dlgOpen = new System.Windows.Forms.OpenFileDialog();
			this.cmdImportTest = new System.Windows.Forms.Button();
			this.cmdAbblicationTest = new System.Windows.Forms.Button();
			this.lblState = new System.Windows.Forms.Label();
			this.SuspendLayout();
			this.drive.BackColor = System.Drawing.SystemColors.Window;
			this.drive.Cursor = System.Windows.Forms.Cursors.Default;
			this.drive.ForeColor = System.Drawing.SystemColors.WindowText;
			this.drive.FormattingEnabled = true;
			System.Drawing.Point point2 = (this.drive.Location = new System.Drawing.Point(192, 16));
			this.drive.Name = "drive";
			System.Drawing.Size size2 = (this.drive.Size = new System.Drawing.Size(225, 21));
			this.drive.TabIndex = 5;
			this.dirListBox.BackColor = System.Drawing.SystemColors.Window;
			this.dirListBox.Cursor = System.Windows.Forms.Cursors.Default;
			this.dirListBox.ForeColor = System.Drawing.SystemColors.WindowText;
			this.dirListBox.FormattingEnabled = true;
			this.dirListBox.IntegralHeight = false;
			point2 = (this.dirListBox.Location = new System.Drawing.Point(192, 40));
			this.dirListBox.Name = "dirListBox";
			size2 = (this.dirListBox.Size = new System.Drawing.Size(225, 126));
			this.dirListBox.TabIndex = 4;
			this.cmdSketchTest.BackColor = System.Drawing.SystemColors.Control;
			this.cmdSketchTest.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdSketchTest.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdSketchTest.Location = new System.Drawing.Point(16, 136));
			this.cmdSketchTest.Name = "cmdSketchTest";
			this.cmdSketchTest.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdSketchTest.Size = new System.Drawing.Size(161, 33));
			this.cmdSketchTest.TabIndex = 2;
			this.cmdSketchTest.Text = "Sketch Test";
			this.cmdSketchTest.UseVisualStyleBackColor = false;
			this.cmdImportTest.BackColor = System.Drawing.SystemColors.Control;
			this.cmdImportTest.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdImportTest.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdImportTest.Location = new System.Drawing.Point(16, 88));
			this.cmdImportTest.Name = "cmdImportTest";
			this.cmdImportTest.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdImportTest.Size = new System.Drawing.Size(161, 33));
			this.cmdImportTest.TabIndex = 1;
			this.cmdImportTest.Text = "Import Test";
			this.cmdImportTest.UseVisualStyleBackColor = false;
			this.cmdAbblicationTest.BackColor = System.Drawing.SystemColors.Control;
			this.cmdAbblicationTest.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdAbblicationTest.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdAbblicationTest.Location = new System.Drawing.Point(16, 40));
			this.cmdAbblicationTest.Name = "cmdAbblicationTest";
			this.cmdAbblicationTest.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdAbblicationTest.Size = new System.Drawing.Size(161, 33));
			this.cmdAbblicationTest.TabIndex = 0;
			this.cmdAbblicationTest.Text = "Application Test";
			this.cmdAbblicationTest.UseVisualStyleBackColor = false;
			this.lblState.BackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.lblState.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblState.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblState.Location = new System.Drawing.Point(16, 8));
			this.lblState.Name = "lblState";
			this.lblState.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblState.Size = new System.Drawing.Size(161, 17));
			this.lblState.TabIndex = 3;
			this.lblState.Text = "         Run Application Tests";
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			size2 = (this.ClientSize = new System.Drawing.Size(430, 178));
			this.Controls.Add(this.drive);
			this.Controls.Add(this.dirListBox);
			this.Controls.Add(this.cmdSketchTest);
			this.Controls.Add(this.cmdImportTest);
			this.Controls.Add(this.cmdAbblicationTest);
			this.Controls.Add(this.lblState);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			point2 = (this.Location = new System.Drawing.Point(3, 29));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmTest";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.Text = "Tests";
			this.ResumeLayout(false);
		}

		private void cmdAbblicationTest_Click(object eventSender, EventArgs eventArgs)
		{
			CApplicationTest cApplicationTest = new CApplicationTest();
			lblState.Text = "Application Test...";
			cApplicationTest.TestIt();
			lblState.Text = "Application Test done.";
			cApplicationTest = null;
		}

		private void cmdImportTest_Click(object eventSender, EventArgs eventArgs)
		{
			CApplicationTest cApplicationTest = new CApplicationTest();
			lblState.Text = "Import Test...";
			cApplicationTest.ImportTest(dirListBox.Path);
			lblState.Text = "Import Test done.";
			cApplicationTest = null;
		}

		private void cmdSketchTest_Click(object eventSender, EventArgs eventArgs)
		{
			CApplicationTest cApplicationTest = new CApplicationTest();
			lblState.Text = "Sketch Test...";
			List<string> list = cApplicationTest.ImportTest(dirListBox.Path, aWaitAfterSketch: true);
			lblState.Text = "Sketch Test done.";
			dlgOpen.DefaultExt = "txt";
			dlgOpen.ShowDialog();
			StreamWriter streamWriter;
			if (Operators.CompareString(dlgOpen.FileName, "", TextCompare: false) != 0)
			{
				File.Delete(dlgOpen.FileName);
				streamWriter = File.CreateText(dlgOpen.FileName);
				foreach (string item in list)
				{
					streamWriter.WriteLine(item);
				}
				streamWriter.Close();
				streamWriter.Dispose();
			}
			Process.Start("\"" + dlgOpen.FileName + "\"");
			cApplicationTest = null;
			list = null;
			streamWriter = null;
		}

		private void drive_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			dirListBox.Path = drive.get_Items(drive.SelectedIndex);
		}
	}
}
