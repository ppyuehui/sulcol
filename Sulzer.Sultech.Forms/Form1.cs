using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class Form1 : Form
	{
		private IContainer components;

		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		[AccessedThroughProperty("Label5")]
		private Label _Label5;

		[AccessedThroughProperty("TextBox1")]
		private TextBox _TextBox1;

		[AccessedThroughProperty("TextBox2")]
		private TextBox _TextBox2;

		[AccessedThroughProperty("ComboBox1")]
		private ComboBox _ComboBox1;

		[AccessedThroughProperty("ComboBox2")]
		private ComboBox _ComboBox2;

		[AccessedThroughProperty("Button1")]
		private Button _Button1;

		[AccessedThroughProperty("Button2")]
		private Button _Button2;

		internal virtual Label Label1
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

		internal virtual Label Label2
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

		internal virtual Label Label3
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

		internal virtual Label Label4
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

		internal virtual Label Label5
		{
			get
			{
				return _Label5;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label5 = value;
			}
		}

		internal virtual TextBox TextBox1
		{
			get
			{
				return _TextBox1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_TextBox1 = value;
			}
		}

		internal virtual TextBox TextBox2
		{
			get
			{
				return _TextBox2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_TextBox2 = value;
			}
		}

		internal virtual ComboBox ComboBox1
		{
			get
			{
				return _ComboBox1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_ComboBox1 = value;
			}
		}

		internal virtual ComboBox ComboBox2
		{
			get
			{
				return _ComboBox2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_ComboBox2 = value;
			}
		}

		internal virtual Button Button1
		{
			get
			{
				return _Button1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Button1 = value;
			}
		}

		internal virtual Button Button2
		{
			get
			{
				return _Button2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Button2 = value;
			}
		}

		[DebuggerNonUserCode]
		public Form1()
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
			this.Label1 = new System.Windows.Forms.Label();
			this.Label2 = new System.Windows.Forms.Label();
			this.Label3 = new System.Windows.Forms.Label();
			this.Label4 = new System.Windows.Forms.Label();
			this.Label5 = new System.Windows.Forms.Label();
			this.TextBox1 = new System.Windows.Forms.TextBox();
			this.TextBox2 = new System.Windows.Forms.TextBox();
			this.ComboBox1 = new System.Windows.Forms.ComboBox();
			this.ComboBox2 = new System.Windows.Forms.ComboBox();
			this.Button1 = new System.Windows.Forms.Button();
			this.Button2 = new System.Windows.Forms.Button();
			this.SuspendLayout();
			this.Label1.AutoSize = true;
			this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			System.Drawing.Point point2 = (this.Label1.Location = new System.Drawing.Point(12, 9));
			this.Label1.Name = "Label1";
			System.Drawing.Size size2 = (this.Label1.Size = new System.Drawing.Size(109, 13));
			this.Label1.TabIndex = 0;
			this.Label1.Text = "Valve Detail Input";
			this.Label2.AutoSize = true;
			point2 = (this.Label2.Location = new System.Drawing.Point(119, 38));
			this.Label2.Name = "Label2";
			size2 = (this.Label2.Size = new System.Drawing.Size(36, 13));
			this.Label2.TabIndex = 1;
			this.Label2.Text = "heavy";
			this.Label3.AutoSize = true;
			point2 = (this.Label3.Location = new System.Drawing.Point(206, 38));
			this.Label3.Name = "Label3";
			size2 = (this.Label3.Size = new System.Drawing.Size(26, 13));
			this.Label3.TabIndex = 2;
			this.Label3.Text = "light";
			this.Label4.AutoSize = true;
			point2 = (this.Label4.Location = new System.Drawing.Point(14, 58));
			this.Label4.Name = "Label4";
			size2 = (this.Label4.Size = new System.Drawing.Size(74, 13));
			this.Label4.TabIndex = 3;
			this.Label4.Text = "Print Summary";
			this.Label5.AutoSize = true;
			point2 = (this.Label5.Location = new System.Drawing.Point(15, 81));
			this.Label5.Name = "Label5";
			size2 = (this.Label5.Size = new System.Drawing.Size(80, 13));
			this.Label5.TabIndex = 4;
			this.Label5.Text = "Thickness [ga]:";
			point2 = (this.TextBox1.Location = new System.Drawing.Point(103, 54));
			this.TextBox1.Name = "TextBox1";
			size2 = (this.TextBox1.Size = new System.Drawing.Size(67, 20));
			this.TextBox1.TabIndex = 5;
			this.TextBox2.BackColor = System.Drawing.SystemColors.Info;
			this.TextBox2.Enabled = false;
			point2 = (this.TextBox2.Location = new System.Drawing.Point(186, 54));
			this.TextBox2.Name = "TextBox2";
			size2 = (this.TextBox2.Size = new System.Drawing.Size(67, 20));
			this.TextBox2.TabIndex = 6;
			this.ComboBox1.FormattingEnabled = true;
			point2 = (this.ComboBox1.Location = new System.Drawing.Point(103, 80));
			this.ComboBox1.Name = "ComboBox1";
			size2 = (this.ComboBox1.Size = new System.Drawing.Size(67, 21));
			this.ComboBox1.TabIndex = 7;
			this.ComboBox2.FormattingEnabled = true;
			point2 = (this.ComboBox2.Location = new System.Drawing.Point(186, 80));
			this.ComboBox2.Name = "ComboBox2";
			size2 = (this.ComboBox2.Size = new System.Drawing.Size(67, 21));
			this.ComboBox2.TabIndex = 8;
			point2 = (this.Button1.Location = new System.Drawing.Point(186, 115));
			this.Button1.Name = "Button1";
			size2 = (this.Button1.Size = new System.Drawing.Size(67, 21));
			this.Button1.TabIndex = 9;
			this.Button1.Text = "OK";
			this.Button1.UseVisualStyleBackColor = true;
			point2 = (this.Button2.Location = new System.Drawing.Point(18, 115));
			this.Button2.Name = "Button2";
			size2 = (this.Button2.Size = new System.Drawing.Size(114, 21));
			this.Button2.TabIndex = 10;
			this.Button2.Text = "Print excl. Summary";
			this.Button2.UseVisualStyleBackColor = true;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			size2 = (this.ClientSize = new System.Drawing.Size(264, 148));
			this.Controls.Add(this.Button2);
			this.Controls.Add(this.Button1);
			this.Controls.Add(this.ComboBox2);
			this.Controls.Add(this.ComboBox1);
			this.Controls.Add(this.TextBox2);
			this.Controls.Add(this.TextBox1);
			this.Controls.Add(this.Label5);
			this.Controls.Add(this.Label4);
			this.Controls.Add(this.Label3);
			this.Controls.Add(this.Label2);
			this.Controls.Add(this.Label1);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			point2 = (this.Location = new System.Drawing.Point(4, 30));
			this.Name = "Form1";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.Text = "Form1";
			this.ResumeLayout(false);
			this.PerformLayout();
		}
	}
}
