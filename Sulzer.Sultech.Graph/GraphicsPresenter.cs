using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Sulzer.Sultech.Graph
{
	public class GraphicsPresenter
	{
		[AccessedThroughProperty("mCanvasObject")]
		private Control _mCanvasObject;

		private bool mDrawingVisible;

		private Color mBackColor;

		private DrawDelegate mDrawmethod;

		private bool mClearBeforePaint;

		private bool mRefreshOnResize;

		private virtual Control mCanvasObject
		{
			get
			{
				return _mCanvasObject;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mCanvasObject_Resize;
				PaintEventHandler value3 = mCanvasObject_Paint;
				if (_mCanvasObject != null)
				{
					_mCanvasObject.Resize -= value2;
					_mCanvasObject.Paint -= value3;
				}
				_mCanvasObject = value;
				if (_mCanvasObject != null)
				{
					_mCanvasObject.Resize += value2;
					_mCanvasObject.Paint += value3;
				}
			}
		}

		public Control CanvasObject
		{
			get
			{
				return mCanvasObject;
			}
			set
			{
				mCanvasObject = value;
			}
		}

		private bool DrawingVisible
		{
			get
			{
				return mDrawingVisible;
			}
			set
			{
				mDrawingVisible = value;
			}
		}

		public DrawDelegate Drawmethod
		{
			get
			{
				return mDrawmethod;
			}
			set
			{
				mDrawmethod = value;
			}
		}

		public Color BackColor
		{
			get
			{
				return mBackColor;
			}
			set
			{
				mBackColor = value;
			}
		}

		public bool ClearBeforePaint
		{
			get
			{
				return mClearBeforePaint;
			}
			set
			{
				mClearBeforePaint = value;
			}
		}

		public bool RefreshOnResize
		{
			get
			{
				return mRefreshOnResize;
			}
			set
			{
				mRefreshOnResize = value;
			}
		}

		public GraphicsPresenter(Control aCanvasObject, DrawDelegate aDrawmethod)
		{
			DrawingVisible = false;
			BackColor = SystemColors.Window;
			CanvasObject = aCanvasObject;
			Drawmethod = aDrawmethod;
			ClearBeforePaint = true;
			RefreshOnResize = false;
		}

		private void mCanvasObject_Paint(object sender, PaintEventArgs e)
		{
			Refresh();
		}

		private void mCanvasObject_Resize(object sender, EventArgs e)
		{
			if (RefreshOnResize)
			{
				Refresh();
			}
		}

		public void Refresh()
		{
			if (DrawingVisible)
			{
				Draw();
			}
		}

		public void Draw()
		{
			if (ClearBeforePaint)
			{
				Clear();
				Application.DoEvents();
			}
			DrawingVisible = true;
			if (CanvasObject != null)
			{
				Graphics graphics = CanvasObject.CreateGraphics();
				mDrawmethod(graphics, CanvasObject.Height, CanvasObject.Width);
				graphics.Dispose();
			}
		}

		public void Clear()
		{
			if (CanvasObject != null)
			{
				Graphics graphics = CanvasObject.CreateGraphics();
				CanvasObject.CreateGraphics().Clear(BackColor);
				graphics.Dispose();
			}
			DrawingVisible = false;
		}
	}
}
