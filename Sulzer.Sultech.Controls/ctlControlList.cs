using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Forms;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Controls
{
	[DesignerGenerated]
	public class ctlControlList : UserControl, IEnumerable
	{
		[ProgId("OnCurrentControlChangeEventArgs_NET.OnCurrentControlChangeEventArgs")]
		public sealed class OnCurrentControlChangeEventArgs : EventArgs
		{
			public UserControl CurrentControl;

			public OnCurrentControlChangeEventArgs(ref UserControl aCurrentControl)
			{
				CurrentControl = aCurrentControl;
			}
		}

		public delegate void OnCurrentControlChangeEventHandler(object Sender, OnCurrentControlChangeEventArgs e);

		public delegate void OnControlsCollectionChangeEventHandler(object Sender, EventArgs e);

		private IContainer components;

		[AccessedThroughProperty("ctlVScroll")]
		private VScrollBar _ctlVScroll;

		private CBorderChanger mBorderChanger;

		private UserControl mCurrentControl;

		private Collection mControls;

		private string type;

		private OnCurrentControlChangeEventHandler OnCurrentControlChangeEvent;

		private OnControlsCollectionChangeEventHandler OnControlsCollectionChangeEvent;

		internal virtual VScrollBar ctlVScroll
		{
			get
			{
				return _ctlVScroll;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ScrollEventHandler value2 = ctlVScroll_Scroll;
				EventHandler value3 = ctlVScroll_ValueChanged;
				if (_ctlVScroll != null)
				{
					_ctlVScroll.Scroll -= value2;
					_ctlVScroll.ValueChanged -= value3;
				}
				_ctlVScroll = value;
				if (_ctlVScroll != null)
				{
					_ctlVScroll.Scroll += value2;
					_ctlVScroll.ValueChanged += value3;
				}
			}
		}

		public Control this[string aKey] => (Control)mControls[aKey];

		public Control this[short aIndex] => (Control)mControls[aIndex];

		public short Count => checked((short)mControls.Count);

		public Collection ControlColl => mControls;

		public event OnCurrentControlChangeEventHandler OnCurrentControlChange
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				OnCurrentControlChangeEvent = (OnCurrentControlChangeEventHandler)Delegate.Combine(OnCurrentControlChangeEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				OnCurrentControlChangeEvent = (OnCurrentControlChangeEventHandler)Delegate.Remove(OnCurrentControlChangeEvent, value);
			}
		}

		public event OnControlsCollectionChangeEventHandler OnControlsCollectionChange
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				OnControlsCollectionChangeEvent = (OnControlsCollectionChangeEventHandler)Delegate.Combine(OnControlsCollectionChangeEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				OnControlsCollectionChangeEvent = (OnControlsCollectionChangeEventHandler)Delegate.Remove(OnControlsCollectionChangeEvent, value);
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
			this.ctlVScroll = new System.Windows.Forms.VScrollBar();
			this.SuspendLayout();
			this.ctlVScroll.Cursor = System.Windows.Forms.Cursors.Default;
			this.ctlVScroll.LargeChange = 1;
			System.Drawing.Point point2 = (this.ctlVScroll.Location = new System.Drawing.Point(296, 0));
			this.ctlVScroll.Maximum = 32767;
			this.ctlVScroll.Name = "ctlVScroll";
			System.Drawing.Size size2 = (this.ctlVScroll.Size = new System.Drawing.Size(17, 241));
			this.ctlVScroll.TabIndex = 0;
			this.Controls.Add(this.ctlVScroll);
			this.Name = "ctlControlList";
			size2 = (this.Size = new System.Drawing.Size(320, 505));
			this.ResumeLayout(false);
		}

		public ctlControlList()
		{
			base.Disposed += ctlControlList_Disposed;
			base.MouseWheel += ctlControlList_MouseWheel;
			base.Resize += ctlControlList_Resize;
			type = "<undefined>";
			InitializeComponent();
			UserControl_Initialize();
		}

		public void SetFirstAsCurrent()
		{
			FormAccess.FormMain().SuspendLayout();
			SuspendLayout();
			ctlVScroll.Value = 1;
			if (mControls.Count > 0)
			{
				NewLateBinding.LateCall(mControls[1], null, "Focus", new object[0], null, null, null, IgnoreReturn: true);
			}
			ResumeLayout();
			FormAccess.FormMain().ResumeLayout();
		}

		public UserControl GetCurrentControl()
		{
			return mCurrentControl;
		}

		public string GetSelectedText()
		{
			string text = null;
			if (mCurrentControl != null && mCurrentControl.ActiveControl != null)
			{
				if (mCurrentControl.ActiveControl is TextBox)
				{
					text = ((TextBox)mCurrentControl.ActiveControl).SelectedText;
				}
				else if (mCurrentControl.ActiveControl is ComboBox)
				{
					text = mCurrentControl.ActiveControl.Text;
				}
				else if (mCurrentControl.ActiveControl is ctlControlList)
				{
					text = ((ctlControlList)mCurrentControl.ActiveControl).GetSelectedText();
				}
			}
			if (text == null)
			{
				text = string.Empty;
			}
			return text;
		}

		public void SetSelectedText(string aText)
		{
			if (mCurrentControl != null && mCurrentControl.ActiveControl != null)
			{
				if (mCurrentControl.ActiveControl is TextBox)
				{
					((TextBox)mCurrentControl.ActiveControl).SelectedText = aText;
				}
				else if (mCurrentControl.ActiveControl is ComboBox)
				{
					((ComboBox)mCurrentControl.ActiveControl).SelectedText = aText;
				}
				else if (mCurrentControl.ActiveControl is ctlControlList)
				{
					((ctlControlList)mCurrentControl.ActiveControl).SetSelectedText(aText);
				}
			}
		}

		public void SetCurrentControl(UserControl aUserControl)
		{
			if (mCurrentControl != null && !mCurrentControl.IsDisposed)
			{
				try
				{
					mBorderChanger.BorderStyleRaised(mCurrentControl.Handle.ToInt32(), Undo: true);
					mBorderChanger.BorderStyleSunken(mCurrentControl.Handle.ToInt32());
				}
				catch (Exception projectError)
				{
					ProjectData.SetProjectError(projectError);
					ProjectData.ClearProjectError();
				}
			}
			if (aUserControl == null)
			{
				mCurrentControl = null;
			}
			else
			{
				mCurrentControl = aUserControl;
				mBorderChanger.BorderStyleSunken(mCurrentControl.Handle.ToInt32(), Undo: true);
				mBorderChanger.BorderStyleRaised(mCurrentControl.Handle.ToInt32());
			}
			OnCurrentControlChangeEvent?.Invoke(this, new OnCurrentControlChangeEventArgs(ref mCurrentControl));
		}

		public UserControl Add(UserControl aControl, string aKey)
		{
			UserControl userControl = null;
			checked
			{
				if (!mControls.Contains(aKey))
				{
					Controls.Add(aControl);
					InitControl(aControl);
					mControls.Add(aControl, aKey);
					RePaint();
					if (aControl.Top + aControl.Height > Height)
					{
						ctlVScroll.Value = ctlVScroll.Maximum - ctlVScroll.LargeChange + 1 - 1;
					}
					OnControlsCollectionChangeEvent?.Invoke(this, null);
					userControl = aControl;
				}
				if (userControl != null)
				{
					type = userControl.GetType().ToString();
				}
				return userControl;
			}
		}

		public void Remove(string aKey)
		{
			if (mControls.Contains(aKey))
			{
				Control control = this[aKey];
				bool flag = default(bool);
				if (GetIndexOfKey(aKey) == mControls.Count)
				{
					flag = true;
				}
				mControls.Remove(aKey);
				Controls.Remove(control);
				control.Dispose();
				if (flag & (mControls.Count > 0))
				{
					NewLateBinding.LateCall(mControls[mControls.Count], null, "Focus", new object[0], null, null, null, IgnoreReturn: true);
				}
				else
				{
					SetCurrentControl(null);
					Parent.Focus();
				}
				RePaint();
				OnControlsCollectionChangeEvent?.Invoke(this, null);
			}
		}

		public Control InsertBefore(Control aControl, string aKey, string aBeforeKey)
		{
			Control result = null;
			if (mControls.Contains(aBeforeKey) & !mControls.Contains(aKey))
			{
				Controls.Add(aControl);
				InitControl(aControl);
				mControls.Add(aControl, aKey, aBeforeKey);
				RePaint();
				OnControlsCollectionChangeEvent?.Invoke(this, null);
				result = aControl;
			}
			return result;
		}

		public Control Replace(Control aNewControl, string aNewKey, string aOldKey)
		{
			Control result = null;
			if (mControls.Contains(aOldKey) & !mControls.Contains(aNewKey))
			{
				result = InsertBefore(aNewControl, aNewKey, aOldKey);
				Remove(aOldKey);
			}
			return result;
		}

		public void Clear()
		{
			if (mControls == null)
			{
				mControls = new Collection();
			}
			if (mControls.Count != 0)
			{
				SetCurrentControl(null);
				Control control;
				while (mControls.Count != 0)
				{
					control = (Control)mControls[1];
					Application.DoEvents();
					Controls.Remove(control);
					mControls.Remove(1);
					control.Dispose();
					control = null;
				}
				RePaint();
				OnControlsCollectionChangeEvent?.Invoke(this, null);
				control = null;
			}
		}

		private void UserControl_Initialize()
		{
			mBorderChanger = new CBorderChanger();
			mControls = new Collection();
			BackColor = SystemColors.Control;
			ctlVScroll.Minimum = 1;
			ctlVScroll.Visible = false;
			ctlVScroll.TabStop = false;
			ctlVScroll.ValueChanged += ctlVScroll_ValueChanged;
			ctlVScroll.Scroll += ctlVScroll_Scroll;
		}

		public IEnumerator GetEnumerator()
		{
			if (mControls != null)
			{
				return mControls.GetEnumerator();
			}
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in GetEnumerator
			return this.GetEnumerator();
		}

		private void ctlControlList_Disposed(object sender, EventArgs e)
		{
			Unload();
		}

		public void Unload()
		{
			ctlVScroll.ValueChanged -= ctlVScroll_ValueChanged;
			ctlVScroll.Scroll -= ctlVScroll_Scroll;
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = Controls.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Control control = (Control)enumerator.Current;
					if (control is SulcolTray)
					{
						((SulcolTray)control).DoDisposing();
					}
					if (control is SulcolPacking)
					{
						((SulcolPacking)control).DoDisposing();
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
			mBorderChanger = null;
			mControls = null;
		}

		private void ctlControlList_MouseWheel(object sender, MouseEventArgs e)
		{
			ControlScroll(e);
		}

		private void ctlControlList_Resize(object eventSender, EventArgs eventArgs)
		{
			ctlVScroll.Top = 0;
			ctlVScroll.Left = checked(Width - ctlVScroll.Width);
			ctlVScroll.Height = Height;
		}

		public void RePaint()
		{
			SuspendLayout();
			ctlVScroll.Maximum = Conversions.ToInteger(Interaction.IIf(Count <= 0, 1, Count));
			Control control = FormAccess.FormMain().ActiveControl;
			checked
			{
				if (mControls.Count > 0)
				{
					if (ctlVScroll.Value < 1)
					{
						ctlVScroll.Value = 1;
					}
					short num = (short)ctlVScroll.Value;
					for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
					{
						this[num2].Top = -32000;
					}
					short num3 = (short)ctlVScroll.Value;
					short count = Count;
					int num5 = default(int);
					for (short num4 = num3; num4 <= count; num4 = (short)unchecked(num4 + 1))
					{
						this[num4].Top = num5;
						num5 += this[num4].Height;
					}
					if (num5 > Height)
					{
						ctlVScroll.Visible = true;
					}
					else if (ctlVScroll.Value == ctlVScroll.Minimum)
					{
						ctlVScroll.Visible = false;
					}
				}
				ResumeLayout();
				control.Focus();
			}
		}

		private void InitControl(Control aUserControl)
		{
			if (Visible)
			{
				aUserControl.Visible = true;
				aUserControl.Focus();
			}
		}

		public short GetIndexOfKey(string aKey)
		{
			for (short num = 1; num <= mControls.Count; num = checked((short)(num + 1)))
			{
				if (mControls[aKey].Equals(RuntimeHelpers.GetObjectValue(mControls[num])))
				{
					return num;
				}
			}
			short result = default(short);
			return result;
		}

		public void ScrollToControlOfIndex(double aIndex)
		{
			aIndex = mdlSupport.Max(0.0, aIndex);
			ctlVScroll.Value = checked((int)Math.Round(mdlSupport.Min(aIndex, ctlVScroll.Maximum - ctlVScroll.LargeChange)));
		}

		private void ctlVScroll_Scroll(object eventSender, ScrollEventArgs eventArgs)
		{
			FormAccess.FormInfoTag().DoOnPaint(Conversions.ToString(eventArgs.NewValue) + " of " + Conversions.ToString(ctlVScroll.Maximum));
		}

		private void ctlVScroll_ValueChanged(object sender, EventArgs e)
		{
			RePaint();
		}

		public void ControlScroll(MouseEventArgs e)
		{
			if (!ctlVScroll.Visible)
			{
				return;
			}
			checked
			{
				if (e.Delta < 0)
				{
					if (ctlVScroll.Value < ctlVScroll.Maximum)
					{
						ctlVScroll.Value++;
					}
				}
				else if (e.Delta > 0 && ctlVScroll.Value > ctlVScroll.Minimum)
				{
					ctlVScroll.Value--;
				}
			}
		}
	}
}
