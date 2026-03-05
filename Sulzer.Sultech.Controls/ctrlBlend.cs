using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Sulzer.Sultech.Controls
{
	[DesignerGenerated]
	public class ctrlBlend : UserControl
	{
		public enum eBlendInMethod
		{
			bimBottomToTop,
			bimBottomRightToTopLeft
		}

		private struct POINTAPI
		{
			public int X;

			public int Y;
		}

		private struct RECT
		{
			public int Left;

			public int Top;

			public int Right;

			public int Bottom;
		}

		private struct WINDOWPLACEMENT
		{
			public int length;

			public int flags;

			public int showCmd;

			public POINTAPI ptMinPosition;

			public POINTAPI ptMaxPosition;

			public RECT rcNormalPosition;
		}

		private IContainer components;

		[AccessedThroughProperty("tmrBlend")]
		private Timer _tmrBlend;

		private const short GWL_USERDATA = -21;

		private Control mControl;

		private Control mControlToCenter;

		private WINDOWPLACEMENT NIRVANA;

		private POINTAPI Max;

		private POINTAPI cur;

		private POINTAPI delta;

		private eBlendInMethod mBlendInMethod;

		internal virtual Timer tmrBlend
		{
			get
			{
				return _tmrBlend;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = tmrBlend_Tick;
				if (_tmrBlend != null)
				{
					_tmrBlend.Tick -= value2;
				}
				_tmrBlend = value;
				if (_tmrBlend != null)
				{
					_tmrBlend.Tick += value2;
				}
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
			this.tmrBlend = new System.Windows.Forms.Timer(this.components);
			this.SuspendLayout();
			this.tmrBlend.Interval = 1;
			this.BackColor = System.Drawing.Color.FromArgb(255, 128, 0);
			this.Name = "ctrlBlend";
			System.Drawing.Size size2 = (this.Size = new System.Drawing.Size(50, 41));
			this.ResumeLayout(false);
		}

		[DllImport("user32", CharSet = CharSet.Ansi, EntryPoint = "GetWindowLongA", ExactSpelling = true, SetLastError = true)]
		private static extern int GetWindowLong(int hWnd, int nIndex);

		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		private static extern int SetParent(int hWndChild, int hWndNewParent);

		[DllImport("user32", CharSet = CharSet.Ansi, EntryPoint = "SetWindowLongA", ExactSpelling = true, SetLastError = true)]
		private static extern int SetWindowLong(int hWnd, int nIndex, int dwNewLong);

		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		private static extern int GetParent(int hWnd);

		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		private static extern int GetWindowPlacement(int hWnd, ref WINDOWPLACEMENT lpwndpl);

		[DllImport("user32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		private static extern int SetWindowPlacement(int hWnd, ref WINDOWPLACEMENT lpwndpl);

		[DebuggerNonUserCode]
		public ctrlBlend()
		{
			base.Disposed += ctrlBlend_Disposed;
			InitializeComponent();
			InitControl();
		}

		public void BlendIn(Control aControl, Control aControlToCenter, int aHirarchyStep = 0, eBlendInMethod aBlendInMethod = eBlendInMethod.bimBottomToTop)
		{
			mControl = aControl;
			mControlToCenter = aControlToCenter;
			mBlendInMethod = aBlendInMethod;
			Max.X = 0;
			Max.Y = 0;
			cur.X = 0;
			cur.Y = 0;
			delta.X = 0;
			delta.Y = 0;
			SetParentEx(aControl.Handle.ToInt32(), base.Handle.ToInt32());
			aControl.Top = 0;
			aControl.Left = 0;
			base.Width = aControl.Width;
			base.Height = aControl.Height;
			aControl.Enabled = true;
			aControl.Visible = true;
			int num = aControlToCenter.Handle.ToInt32();
			checked
			{
				short num2 = (short)(aHirarchyStep - 1);
				WINDOWPLACEMENT lpwndpl = default(WINDOWPLACEMENT);
				for (short num3 = 0; num3 <= num2; num3 = (short)unchecked(num3 + 1))
				{
					num = ParentOf(num);
					GetWindowPlacement(num, ref lpwndpl);
					delta.X += lpwndpl.rcNormalPosition.Left;
					delta.Y += lpwndpl.rcNormalPosition.Top;
				}
				num = ParentOf(num);
				SetParentEx(base.Handle.ToInt32(), num);
				switch (mBlendInMethod)
				{
				case eBlendInMethod.bimBottomToTop:
					Max.X = (int)Math.Round((double)mControlToCenter.Width / 2.0 - (double)mControl.Width / 2.0);
					Max.Y = (int)Math.Round((double)mControlToCenter.Height / 2.0 - (double)mControl.Height / 2.0);
					cur.X = Max.X;
					cur.Y = mControlToCenter.Height;
					break;
				case eBlendInMethod.bimBottomRightToTopLeft:
					Max.X = -(mControl.Width - mControlToCenter.Width);
					Max.Y = -(mControl.Height - mControlToCenter.Height);
					cur.X = mControlToCenter.Width;
					cur.Y = mControlToCenter.Height;
					break;
				}
				PositionMe();
				tmrBlend.Interval = 20;
				tmrBlend.Enabled = true;
			}
		}

		private void PositionMe()
		{
			WINDOWPLACEMENT lpwndpl = default(WINDOWPLACEMENT);
			GetWindowPlacement(mControlToCenter.Handle.ToInt32(), ref lpwndpl);
			checked
			{
				lpwndpl.rcNormalPosition.Left = lpwndpl.rcNormalPosition.Left + cur.X + delta.X;
				lpwndpl.rcNormalPosition.Top = lpwndpl.rcNormalPosition.Top + cur.Y + delta.Y;
				lpwndpl.rcNormalPosition.Right = lpwndpl.rcNormalPosition.Left + mControl.Width;
				lpwndpl.rcNormalPosition.Bottom = lpwndpl.rcNormalPosition.Top + mControl.Height;
				SetWindowPlacement(base.Handle.ToInt32(), ref lpwndpl);
			}
		}

		private void tmrBlend_Tick(object eventSender, EventArgs eventArgs)
		{
			checked
			{
				switch (mBlendInMethod)
				{
				case eBlendInMethod.bimBottomToTop:
					cur.Y -= 15;
					break;
				case eBlendInMethod.bimBottomRightToTopLeft:
					cur.X -= 15;
					cur.Y = (int)Math.Round((double)cur.Y - 15.0 * ((double)mControl.Height / (double)mControl.Width));
					break;
				}
				PositionMe();
				switch (mBlendInMethod)
				{
				case eBlendInMethod.bimBottomToTop:
					if (cur.Y <= Max.Y)
					{
						tmrBlend.Enabled = false;
					}
					break;
				case eBlendInMethod.bimBottomRightToTopLeft:
					if ((cur.Y <= Max.Y) | (cur.X <= Max.X))
					{
						tmrBlend.Enabled = false;
					}
					break;
				}
			}
		}

		public void BlendOut()
		{
			if (mControl != null)
			{
				ResetParent(base.Handle.ToInt32());
				ResetParent(mControl.Handle.ToInt32());
				mControl.Enabled = false;
				mControl.Visible = false;
				SetWindowPlacement(base.Handle.ToInt32(), ref NIRVANA);
			}
		}

		public int SetParentEx(int ChildWnd, int NewParentWnd)
		{
			int num = SetParent(ChildWnd, NewParentWnd);
			if (GetWindowLong(ChildWnd, -21) == 0)
			{
				SetWindowLong(ChildWnd, -21, num);
				int result = default(int);
				return result;
			}
			return num;
		}

		public bool ResetParent(int ChildWnd, int OldParentWnd = 0)
		{
			int num;
			if (OldParentWnd > 0)
			{
				num = OldParentWnd;
			}
			else
			{
				num = GetWindowLong(ChildWnd, -21);
				SetWindowLong(ChildWnd, -21, 0);
			}
			if (num != 0)
			{
				SetParent(ChildWnd, num);
				bool result = default(bool);
				return result;
			}
			return true;
		}

		private int ParentOf(int aHwnd)
		{
			return GetParent(aHwnd);
		}

		private void InitControl()
		{
			GetWindowPlacement(base.Handle.ToInt32(), ref NIRVANA);
			checked
			{
				NIRVANA.rcNormalPosition.Left = (int)Math.Round((double)NIRVANA.rcNormalPosition.Left + 9000.0);
				NIRVANA.rcNormalPosition.Right = (int)Math.Round((double)NIRVANA.rcNormalPosition.Right + 9000.0);
				NIRVANA.rcNormalPosition.Top = (int)Math.Round((double)NIRVANA.rcNormalPosition.Top + 9000.0);
				NIRVANA.rcNormalPosition.Bottom = (int)Math.Round((double)NIRVANA.rcNormalPosition.Bottom + 9000.0);
			}
		}

		private void ctrlBlend_Disposed(object sender, EventArgs e)
		{
			mControl = null;
			mControlToCenter = null;
		}
	}
}
