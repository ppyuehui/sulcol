using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Sulzer.Sultech.SultechFramework
{
	public class CMRUMenu : IEnumerable
	{
		public delegate void ClickEventHandler(object sender, MruClickedEventArgs eventArgs);

		private const short ALLOWED_MAX = 9;

		private const short MAX_MENU_CAPTION_LENGTH = 50;

		private Collection mMRUs;

		private int mMax;

		private CRegistry mRegistry;

		private ToolStripMenuItem mMenuParentItem;

		private ClickEventHandler ClickEvent;

		public int Max
		{
			get
			{
				return mMax;
			}
			set
			{
				if (value <= 0 || value > 9)
				{
					value = 9;
				}
				mMax = value;
				Collection collection = mMRUs;
				while (collection.Count > mMax)
				{
					collection.Remove(collection.Count);
				}
				collection = null;
				Refresh();
			}
		}

		public event ClickEventHandler Click
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				ClickEvent = (ClickEventHandler)Delegate.Combine(ClickEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				ClickEvent = (ClickEventHandler)Delegate.Remove(ClickEvent, value);
			}
		}

		public void Init(ToolStripMenuItem aMenuArray, CRegistry aRegistry)
		{
			mMenuParentItem = aMenuArray;
			mRegistry = aRegistry;
			ReadMRUs();
		}

		public void ReadMRUs()
		{
			mMRUs = new Collection();
			List<object> valuesInKey = mRegistry.GetValuesInKey("MRU");
			mMax = Conversions.ToInteger(mRegistry.ReadValue("MRU", "Max", Conversions.ToString(4)));
			Collection collection = mMRUs;
			checked
			{
				int num = valuesInKey.Count - 1;
				for (int i = 1; i <= num; i++)
				{
					try
					{
						collection.Add(Conversions.ToString(valuesInKey[i]), Conversions.ToString(valuesInKey[i]));
					}
					catch (Exception projectError)
					{
						ProjectData.SetProjectError(projectError);
						ProjectData.ClearProjectError();
					}
				}
				collection = null;
				Refresh();
			}
		}

		public void StoreMRUs()
		{
			if (mRegistry != null)
			{
				mRegistry.WriteValue("MRU", "Max", Conversions.ToString(mMax));
				int count = mMRUs.Count;
				for (int i = 1; i <= count; i = checked(i + 1))
				{
					mRegistry.WriteValue("MRU", "MRU" + Conversions.ToString(i), Conversions.ToString(mMRUs[i]));
				}
			}
		}

		public void Add(string aItem)
		{
			if (mMRUs.Contains(aItem))
			{
				mMRUs.Remove(aItem);
			}
			Collection collection = mMRUs;
			if (collection.Count > 0)
			{
				collection.Add(aItem, aItem, 1);
			}
			else
			{
				collection.Add(aItem, aItem);
			}
			if (collection.Count > mMax)
			{
				collection.Remove(collection.Count);
			}
			Refresh();
			collection = null;
		}

		public void Refresh()
		{
			mMenuParentItem.DropDownItems.Clear();
			mMenuParentItem.Enabled = (mMRUs != null) & (mMRUs.Count > 0);
			if (mMenuParentItem.Enabled)
			{
				int count = mMRUs.Count;
				for (int i = 1; i <= count; i = checked(i + 1))
				{
					ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
					toolStripMenuItem.Text = "&" + Conversions.ToString(i) + " " + GetMenuCaption(Conversions.ToString(mMRUs[i]));
					toolStripMenuItem.Tag = RuntimeHelpers.GetObjectValue(mMRUs[i]);
					toolStripMenuItem.Visible = true;
					toolStripMenuItem.Click += DoOnMenuItemClick;
					mMenuParentItem.DropDownItems.Add(toolStripMenuItem);
				}
			}
		}

		private void DoOnMenuItemClick(object sender, EventArgs eventArgs)
		{
			if (sender is ToolStripMenuItem)
			{
				ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)sender;
				MruClickedEventArgs mruClickedEventArgs = new MruClickedEventArgs();
				mruClickedEventArgs.AssociatedFilename = Conversions.ToString(toolStripMenuItem.Tag);
				ClickEvent?.Invoke(RuntimeHelpers.GetObjectValue(sender), mruClickedEventArgs);
			}
		}

		private string GetMenuCaption(string aCaption)
		{
			string empty = string.Empty;
			checked
			{
				short num = (short)Strings.Len(aCaption);
				if (num > 50)
				{
					empty = aCaption.Substring(0, 5);
					return empty + "..." + aCaption.Substring(aCaption.Length - 50 + 5);
				}
				return aCaption;
			}
		}

		public void SelectItem(string KeyIndex)
		{
			Collection collection = mMRUs;
			if (collection.Count > 1)
			{
				string text = Conversions.ToString(mMRUs[KeyIndex]);
				collection.Remove(KeyIndex);
				collection.Add(text, text, 1);
			}
			collection = null;
			Refresh();
		}

		public IEnumerator GetEnumerator()
		{
			return mMRUs.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in GetEnumerator
			return this.GetEnumerator();
		}

		public CMRUMenu()
		{
			mMRUs = new Collection();
		}

		protected override void Finalize()
		{
			if (mMenuParentItem != null)
			{
				mMenuParentItem.Enabled = false;
				mMenuParentItem.DropDownItems.Clear();
				mMenuParentItem = null;
			}
			base.Finalize();
		}
	}
}
