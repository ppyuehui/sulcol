using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Sulzer.Sultech.Controls
{
	[DesignerGenerated]
	public class ctlItemChooser : UserControl
	{
		public delegate void ChooseFirstEventHandler(object Sender, EventArgs e);

		public delegate void ChoosePrevEventHandler(object Sender, EventArgs e);

		public delegate void ChooseNextEventHandler(object Sender, EventArgs e);

		public delegate void ChooseLastEventHandler(object Sender, EventArgs e);

		private IContainer components;

		[AccessedThroughProperty("txtChoosenItem")]
		private TextBox _txtChoosenItem;

		[AccessedThroughProperty("cmdNext")]
		private Button _cmdNext;

		[AccessedThroughProperty("cmdLast")]
		private Button _cmdLast;

		[AccessedThroughProperty("cmdPrev")]
		private Button _cmdPrev;

		[AccessedThroughProperty("cmdFirst")]
		private Button _cmdFirst;

		private ChooseFirstEventHandler ChooseFirstEvent;

		private ChoosePrevEventHandler ChoosePrevEvent;

		private ChooseNextEventHandler ChooseNextEvent;

		private ChooseLastEventHandler ChooseLastEvent;

		internal virtual TextBox txtChoosenItem
		{
			get
			{
				return _txtChoosenItem;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtChoosenItem = value;
			}
		}

		internal virtual Button cmdNext
		{
			get
			{
				return _cmdNext;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdNext_Click;
				if (_cmdNext != null)
				{
					_cmdNext.Click -= value2;
				}
				_cmdNext = value;
				if (_cmdNext != null)
				{
					_cmdNext.Click += value2;
				}
			}
		}

		internal virtual Button cmdLast
		{
			get
			{
				return _cmdLast;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdLast_Click;
				if (_cmdLast != null)
				{
					_cmdLast.Click -= value2;
				}
				_cmdLast = value;
				if (_cmdLast != null)
				{
					_cmdLast.Click += value2;
				}
			}
		}

		internal virtual Button cmdPrev
		{
			get
			{
				return _cmdPrev;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdPrev_Click;
				if (_cmdPrev != null)
				{
					_cmdPrev.Click -= value2;
				}
				_cmdPrev = value;
				if (_cmdPrev != null)
				{
					_cmdPrev.Click += value2;
				}
			}
		}

		internal virtual Button cmdFirst
		{
			get
			{
				return _cmdFirst;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdFirst_Click;
				if (_cmdFirst != null)
				{
					_cmdFirst.Click -= value2;
				}
				_cmdFirst = value;
				if (_cmdFirst != null)
				{
					_cmdFirst.Click += value2;
				}
			}
		}

		public string ChoosenItemText
		{
			set
			{
				txtChoosenItem.Text = value;
			}
		}

		public event ChooseFirstEventHandler ChooseFirst
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				ChooseFirstEvent = (ChooseFirstEventHandler)Delegate.Combine(ChooseFirstEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				ChooseFirstEvent = (ChooseFirstEventHandler)Delegate.Remove(ChooseFirstEvent, value);
			}
		}

		public event ChoosePrevEventHandler ChoosePrev
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				ChoosePrevEvent = (ChoosePrevEventHandler)Delegate.Combine(ChoosePrevEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				ChoosePrevEvent = (ChoosePrevEventHandler)Delegate.Remove(ChoosePrevEvent, value);
			}
		}

		public event ChooseNextEventHandler ChooseNext
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				ChooseNextEvent = (ChooseNextEventHandler)Delegate.Combine(ChooseNextEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				ChooseNextEvent = (ChooseNextEventHandler)Delegate.Remove(ChooseNextEvent, value);
			}
		}

		public event ChooseLastEventHandler ChooseLast
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				ChooseLastEvent = (ChooseLastEventHandler)Delegate.Combine(ChooseLastEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				ChooseLastEvent = (ChooseLastEventHandler)Delegate.Remove(ChooseLastEvent, value);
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Controls.ctlItemChooser));
			this.txtChoosenItem = new System.Windows.Forms.TextBox();
			this.cmdNext = new System.Windows.Forms.Button();
			this.cmdLast = new System.Windows.Forms.Button();
			this.cmdPrev = new System.Windows.Forms.Button();
			this.cmdFirst = new System.Windows.Forms.Button();
			this.SuspendLayout();
			this.txtChoosenItem.AcceptsReturn = true;
			this.txtChoosenItem.BackColor = System.Drawing.SystemColors.Menu;
			this.txtChoosenItem.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtChoosenItem.ForeColor = System.Drawing.SystemColors.WindowText;
			System.Drawing.Point point2 = (this.txtChoosenItem.Location = new System.Drawing.Point(136, 0));
			this.txtChoosenItem.MaxLength = 0;
			this.txtChoosenItem.Name = "txtChoosenItem";
			this.txtChoosenItem.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.txtChoosenItem.Size = new System.Drawing.Size(369, 73));
			this.txtChoosenItem.TabIndex = 4;
			this.txtChoosenItem.Text = "Text1";
			this.txtChoosenItem.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.cmdNext.BackColor = System.Drawing.SystemColors.Control;
			this.cmdNext.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdNext.ForeColor = System.Drawing.SystemColors.ControlText;
			this.cmdNext.Image = (System.Drawing.Image)resources.GetObject("cmdNext.Image");
			point2 = (this.cmdNext.Location = new System.Drawing.Point(504, 0));
			this.cmdNext.Name = "cmdNext";
			this.cmdNext.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdNext.Size = new System.Drawing.Size(73, 73));
			this.cmdNext.TabIndex = 3;
			this.cmdNext.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.cmdNext.UseVisualStyleBackColor = false;
			this.cmdLast.BackColor = System.Drawing.SystemColors.Control;
			this.cmdLast.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdLast.ForeColor = System.Drawing.SystemColors.ControlText;
			this.cmdLast.Image = (System.Drawing.Image)resources.GetObject("cmdLast.Image");
			point2 = (this.cmdLast.Location = new System.Drawing.Point(576, 0));
			this.cmdLast.Name = "cmdLast";
			this.cmdLast.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdLast.Size = new System.Drawing.Size(73, 73));
			this.cmdLast.TabIndex = 2;
			this.cmdLast.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.cmdLast.UseVisualStyleBackColor = false;
			this.cmdPrev.BackColor = System.Drawing.SystemColors.Control;
			this.cmdPrev.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdPrev.ForeColor = System.Drawing.SystemColors.ControlText;
			this.cmdPrev.Image = (System.Drawing.Image)resources.GetObject("cmdPrev.Image");
			point2 = (this.cmdPrev.Location = new System.Drawing.Point(72, 0));
			this.cmdPrev.Name = "cmdPrev";
			this.cmdPrev.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdPrev.Size = new System.Drawing.Size(65, 73));
			this.cmdPrev.TabIndex = 1;
			this.cmdPrev.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.cmdPrev.UseVisualStyleBackColor = false;
			this.cmdFirst.BackColor = System.Drawing.SystemColors.Control;
			this.cmdFirst.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdFirst.ForeColor = System.Drawing.SystemColors.ControlText;
			this.cmdFirst.Image = (System.Drawing.Image)resources.GetObject("cmdFirst.Image");
			point2 = (this.cmdFirst.Location = new System.Drawing.Point(0, 0));
			this.cmdFirst.Name = "cmdFirst";
			this.cmdFirst.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdFirst.Size = new System.Drawing.Size(73, 73));
			this.cmdFirst.TabIndex = 0;
			this.cmdFirst.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.cmdFirst.UseVisualStyleBackColor = false;
			this.Controls.Add(this.txtChoosenItem);
			this.Controls.Add(this.cmdNext);
			this.Controls.Add(this.cmdLast);
			this.Controls.Add(this.cmdPrev);
			this.Controls.Add(this.cmdFirst);
			this.Name = "ctlItemChooser";
			size2 = (this.Size = new System.Drawing.Size(652, 75));
			this.ResumeLayout(false);
		}

		public ctlItemChooser()
		{
			base.Resize += ctlItemChooser_Resize;
			base.Disposed += ctlItemChooser_Disposed;
			InitializeComponent();
		}

		private void cmdFirst_Click(object eventSender, EventArgs eventArgs)
		{
			ChooseFirstEvent?.Invoke(this, null);
		}

		private void cmdLast_Click(object eventSender, EventArgs eventArgs)
		{
			ChooseLastEvent?.Invoke(this, null);
		}

		private void cmdNext_Click(object eventSender, EventArgs eventArgs)
		{
			ChooseNextEvent?.Invoke(this, null);
		}

		private void cmdPrev_Click(object eventSender, EventArgs eventArgs)
		{
			ChoosePrevEvent?.Invoke(this, null);
		}

		private void ctlItemChooser_Disposed(object sender, EventArgs e)
		{
		}

		private void ctlItemChooser_Resize(object eventSender, EventArgs eventArgs)
		{
			double num = (double)base.Width * 0.3 / 4.0;
			Button button = cmdFirst;
			button.Top = 0;
			button.Left = 0;
			checked
			{
				button.Width = (int)Math.Round(num);
				button.Height = base.Height;
				button = null;
				Button button2 = cmdPrev;
				button2.Top = 0;
				button2.Left = (int)Math.Round(num);
				button2.Width = (int)Math.Round(num);
				button2.Height = base.Height;
				button2 = null;
				Button button3 = cmdNext;
				button3.Top = 0;
				button3.Left = (int)Math.Round((double)base.Width - 2.0 * num);
				button3.Width = (int)Math.Round(num);
				button3.Height = base.Height;
				button3 = null;
				Button button4 = cmdLast;
				button4.Top = 0;
				button4.Left = (int)Math.Round((double)base.Width - num);
				button4.Width = (int)Math.Round(num);
				button4.Height = base.Height;
				button4 = null;
				TextBox textBox = txtChoosenItem;
				textBox.Top = 0;
				textBox.Left = (int)Math.Round(2.0 * num);
				textBox.Height = base.Height;
				textBox.Width = (int)Math.Round((double)base.Width - 4.0 * num);
				textBox = null;
			}
		}
	}
}
