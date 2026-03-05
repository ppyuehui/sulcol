using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Sulzer.Sultech.Controls
{
	public class ExtendedCombobox : ComboBox
	{
		private readonly HashSet<object> mGreyedOutItems;

		private bool mFullyDisableItems;

		private Color mGreyedOutColor;

		public bool FullyDisableItems
		{
			get
			{
				return mFullyDisableItems;
			}
			set
			{
				mFullyDisableItems = value;
			}
		}

		public Color GreyedOutForecolor
		{
			get
			{
				return mGreyedOutColor;
			}
			set
			{
				mGreyedOutColor = value;
			}
		}

		public ExtendedCombobox()
		{
			DrawMode = DrawMode.OwnerDrawFixed;
			mGreyedOutItems = new HashSet<object>();
			mFullyDisableItems = false;
			mGreyedOutColor = Color.FromKnownColor(KnownColor.InactiveCaptionText);
		}

		public void AddGrayedOutItem(object aItem)
		{
			mGreyedOutItems.Add(RuntimeHelpers.GetObjectValue(aItem));
			if (SelectedItem != null && SelectedItem.Equals(RuntimeHelpers.GetObjectValue(aItem)))
			{
				SelectedIndex = FindEnabledIndex(SelectedIndex, aDescending: true);
			}
		}

		public void RemoveGrayedItem(object aItem)
		{
			mGreyedOutItems.Remove(RuntimeHelpers.GetObjectValue(aItem));
		}

		public void ClearGrayedItemSet()
		{
			mGreyedOutItems.Clear();
		}

		protected override void OnDrawItem(DrawItemEventArgs e)
		{
			base.OnDrawItem(e);
			if (e.Index < 0)
			{
				e.DrawBackground();
				return;
			}
			Pen pen = ((!mGreyedOutItems.Contains(RuntimeHelpers.GetObjectValue(Items[e.Index]))) ? new Pen(e.ForeColor) : new Pen(mGreyedOutColor));
			Brush brush = pen.Brush;
			e.DrawBackground();
			e.DrawFocusRectangle();
			e.Graphics.DrawString(Items[e.Index].ToString(), e.Font, brush, e.Bounds.X, e.Bounds.Y);
		}

		protected override void OnSelectedIndexChanged(EventArgs e)
		{
			if (!mFullyDisableItems)
			{
				base.OnSelectedIndexChanged(e);
				return;
			}
			if (mGreyedOutItems.Contains(RuntimeHelpers.GetObjectValue(SelectedItem)))
			{
				int num = FindEnabledIndex(SelectedIndex, aDescending: true);
				if (num == -1)
				{
					num = FindEnabledIndex(SelectedIndex, aDescending: false);
				}
				if (num > -1)
				{
					SelectedIndex = num;
				}
			}
			base.OnSelectedIndexChanged(e);
		}

		private int FindEnabledIndex(int aStartValue, bool aDescending)
		{
			int result = -1;
			checked
			{
				int num;
				int num2;
				if (aDescending)
				{
					aStartValue--;
					num = 0;
					num2 = -1;
				}
				else
				{
					aStartValue++;
					num = Items.Count - 1;
					num2 = 1;
				}
				int num3 = aStartValue;
				int num4 = num;
				int num5 = num2;
				int num6 = num4;
				for (int i = num3; ((num5 >> 31) ^ i) <= ((num5 >> 31) ^ num6); i += num5)
				{
					if (!mGreyedOutItems.Contains(RuntimeHelpers.GetObjectValue(Items[i])))
					{
						result = i;
						break;
					}
				}
				return result;
			}
		}
	}
}
