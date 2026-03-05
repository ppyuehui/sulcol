using System;
using System.Windows.Forms;

namespace Sulzer.Sultech.SultechFramework
{
	public class OnAddEventArgs : EventArgs
	{
		private UserControl mAddedControl;

		public UserControl AddedControl => mAddedControl;

		public OnAddEventArgs(UserControl aAddedControl)
		{
			mAddedControl = aAddedControl;
		}
	}
}
