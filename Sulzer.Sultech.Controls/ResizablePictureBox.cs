using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Sulzer.Sultech.Controls
{
	public class ResizablePictureBox : PictureBox
	{
		public const int HANDLE_LENGTH = 6;

		private const int HANDLE_MIN_DISTANCE = 15;

		private List<PictureBox> mHandles;

		private Point mTopLeftPoint;

		private Point mBottomRightPoint;

		private bool mResizeMode;

		private bool mHandlesInitialized;

		private bool mHandlesInitializing;

		private Bitmap mBitmap;

		private int mOriginalX;

		private int mOriginalY;

		private int mOriginalHeight;

		private int mOriginalWidth;

		private EventHandler<HandleSizeChangedEventArgs> SizeChangedEventEvent;

		public Point TopLeftPoint => mTopLeftPoint;

		public Point BottomRightPoint => mBottomRightPoint;

		public bool ResizeMode => mResizeMode;

		public Bitmap Bitmap => mBitmap;

		public event EventHandler<HandleSizeChangedEventArgs> SizeChangedEvent
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				SizeChangedEventEvent = (EventHandler<HandleSizeChangedEventArgs>)Delegate.Combine(SizeChangedEventEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				SizeChangedEventEvent = (EventHandler<HandleSizeChangedEventArgs>)Delegate.Remove(SizeChangedEventEvent, value);
			}
		}

		public ResizablePictureBox()
		{
			base.Disposed += ResizablePictureBox_Disposed;
			base.Paint += ResizablePictureBox_Paint;
			mResizeMode = false;
			mHandlesInitialized = false;
			mHandlesInitializing = false;
			mHandles = new List<PictureBox>();
		}

		public void ClearHandles()
		{
			//Discarded unreachable code: IL_004b
			SuspendLayout();
			mHandlesInitializing = true;
			foreach (PictureBox mHandle in mHandles)
			{
				Controls.Remove(mHandle);
			}
			while (mHandles.Count > 0)
			{
				mHandles[0].MouseDown -= HandleMouseDown;
				mHandles[0].MouseUp -= HandleMouseUp;
				mHandles[0].MouseMove -= HandleMouseMove;
				mHandles[0].Dispose();
				mHandles[0] = null;
				mHandles.RemoveAt(0);
			}
			mHandlesInitialized = false;
			mHandlesInitializing = false;
			ResumeLayout();
		}

		public void InitializeHandles(Point aTopLeft, Point aBottomRight)
		{
			mTopLeftPoint = aTopLeft;
			mBottomRightPoint = aBottomRight;
			InitializeHandles();
		}

		private void InitializeHandles()
		{
			SuspendLayout();
			mHandlesInitializing = true;
			ClearHandles();
			mHandles = new List<PictureBox>();
			int num = 0;
			do
			{
				mHandles.Add(new PictureBox());
				mHandles[num].Name = "picHandle" + Conversions.ToString(num);
				num = checked(num + 1);
			}
			while (num <= 8);
			foreach (PictureBox mHandle in mHandles)
			{
				mHandle.Height = 6;
				mHandle.Width = 6;
				mHandle.BackColor = Color.Black;
				Controls.Add(mHandle);
				mHandle.Visible = true;
				mHandle.MouseDown += HandleMouseDown;
				mHandle.MouseUp += HandleMouseUp;
				mHandle.MouseMove += HandleMouseMove;
			}
			mHandlesInitialized = true;
			mHandlesInitializing = false;
			ResumeLayout();
		}

		private void HandleMouseDown(object sender, MouseEventArgs e)
		{
			mResizeMode = true;
			mOriginalX = mTopLeftPoint.X;
			mOriginalY = mTopLeftPoint.Y;
			checked
			{
				mOriginalWidth = mBottomRightPoint.X - mTopLeftPoint.X;
				mOriginalHeight = mBottomRightPoint.Y - mTopLeftPoint.Y;
			}
		}

		private void HandleMouseUp(object sender, MouseEventArgs e)
		{
			mResizeMode = false;
			int num = mTopLeftPoint.X;
			int num2 = mTopLeftPoint.Y;
			checked
			{
				int num3 = mBottomRightPoint.X - mTopLeftPoint.X;
				int num4 = mBottomRightPoint.Y - mTopLeftPoint.Y;
				float aDeltaX = num - mOriginalX;
				float aDeltaY = mOriginalY - num2;
				float aDeltaWidth = num3 - mOriginalWidth;
				float aDeltaHeight = mOriginalHeight - num4;
				SizeChangedEventEvent?.Invoke(this, new HandleSizeChangedEventArgs(aDeltaX, aDeltaY, aDeltaWidth, aDeltaHeight));
			}
		}

		private void HandleMouseMove(object sender, MouseEventArgs e)
		{
			PictureBox pictureBox = (PictureBox)sender;
			if (!mResizeMode)
			{
				return;
			}
			checked
			{
				int num = int.Parse(pictureBox.Name.Substring(pictureBox.Name.Length - 1));
				Point aHandlePosition = PointToClient(Cursor.Position);
				if (HandlePointIsValid(num, aHandlePosition))
				{
					switch (num)
					{
					case 0:
						mTopLeftPoint = aHandlePosition;
						break;
					case 1:
						mTopLeftPoint.Y = aHandlePosition.Y;
						break;
					case 2:
						mTopLeftPoint.Y = aHandlePosition.Y;
						mBottomRightPoint.X = aHandlePosition.X + 6;
						break;
					case 3:
						mTopLeftPoint.X = aHandlePosition.X;
						break;
					case 4:
					{
						int num2 = mBottomRightPoint.X - mTopLeftPoint.X;
						int num3 = mBottomRightPoint.Y - mTopLeftPoint.Y;
						int num4 = (int)Math.Round((double)aHandlePosition.X - (double)num2 / 2.0);
						int num5 = (int)Math.Round((double)aHandlePosition.Y - (double)num3 / 2.0);
						mTopLeftPoint.X = num4;
						mTopLeftPoint.Y = num5;
						mBottomRightPoint.X = num4 + num2;
						mBottomRightPoint.Y = num5 + num3;
						break;
					}
					case 5:
						mBottomRightPoint.X = aHandlePosition.X + 6;
						break;
					case 6:
						mTopLeftPoint.X = aHandlePosition.X;
						mBottomRightPoint.Y = aHandlePosition.Y + 6;
						break;
					case 7:
						mBottomRightPoint.Y = aHandlePosition.Y + 6;
						break;
					case 8:
						mBottomRightPoint = aHandlePosition;
						break;
					}
					Refresh();
				}
			}
		}

		private void ResizablePictureBox_Disposed(object sender, EventArgs e)
		{
		}

		private void ResizablePictureBox_Paint(object sender, PaintEventArgs e)
		{
			checked
			{
				if (mHandlesInitialized)
				{
					SuspendLayout();
					mHandlesInitializing = true;
					int num = mTopLeftPoint.X;
					int num2 = (int)Math.Round((double)(mBottomRightPoint.X - mTopLeftPoint.X) / 2.0 - 3.0 + (double)mTopLeftPoint.X);
					int num3 = mBottomRightPoint.X - 6;
					int num4 = mTopLeftPoint.Y;
					int num5 = (int)Math.Round((double)(mBottomRightPoint.Y - mTopLeftPoint.Y) / 2.0 - 3.0 + (double)mTopLeftPoint.Y);
					int num6 = mBottomRightPoint.Y - 6;
					Point point2 = (mHandles[0].Location = new Point(num, num4));
					point2 = (mHandles[1].Location = new Point(num2, num4));
					point2 = (mHandles[2].Location = new Point(num3, num4));
					point2 = (mHandles[3].Location = new Point(num, num5));
					point2 = (mHandles[4].Location = new Point(num2, num5));
					point2 = (mHandles[5].Location = new Point(num3, num5));
					point2 = (mHandles[6].Location = new Point(num, num6));
					point2 = (mHandles[7].Location = new Point(num2, num6));
					point2 = (mHandles[8].Location = new Point(num3, num6));
					mHandles[0].Cursor = Cursors.SizeNWSE;
					mHandles[1].Cursor = Cursors.SizeNS;
					mHandles[2].Cursor = Cursors.SizeNESW;
					mHandles[3].Cursor = Cursors.SizeWE;
					mHandles[4].Cursor = Cursors.SizeAll;
					mHandles[5].Cursor = Cursors.SizeWE;
					mHandles[6].Cursor = Cursors.SizeNESW;
					mHandles[7].Cursor = Cursors.SizeNS;
					mHandles[8].Cursor = Cursors.SizeNWSE;
					mHandlesInitializing = false;
					ResumeLayout();
				}
			}
		}

		private bool HandlePointIsValid(int aHandleIndex, Point aHandlePosition)
		{
			if (aHandleIndex == 4)
			{
				return true;
			}
			checked
			{
				if (aHandleIndex > 2 && aHandlePosition.Y < mTopLeftPoint.Y + 15)
				{
					return false;
				}
				if (aHandleIndex != 0 && aHandleIndex != 3 && aHandleIndex != 6 && aHandlePosition.X < mTopLeftPoint.X + 15)
				{
					return false;
				}
				if (aHandleIndex != 2 && aHandleIndex != 5 && aHandleIndex != 8 && aHandlePosition.X > mBottomRightPoint.X - 15)
				{
					return false;
				}
				if (aHandleIndex < 6 && aHandlePosition.Y > mBottomRightPoint.Y - 15)
				{
					return false;
				}
				return true;
			}
		}

		public Graphics CreateGraphicsObject()
		{
			mBitmap = new Bitmap(Width, Height);
			return Graphics.FromImage(mBitmap);
		}

		protected override void OnPaint(PaintEventArgs pe)
		{
			if (!mHandlesInitializing)
			{
				base.OnPaint(pe);
				if (mBitmap != null)
				{
					pe.Graphics.DrawImage(mBitmap, 0, 0);
				}
			}
		}
	}
}
