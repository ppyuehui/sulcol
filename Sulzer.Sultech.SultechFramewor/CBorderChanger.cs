using System.Runtime.InteropServices;

namespace Sulzer.Sultech.SultechFramework
{
	public class CBorderChanger
	{
		private const int SWP_FRAMECHANGED = 32;

		private const int SWP_NOMOVE = 2;

		private const int SWP_NOOWNERZORDER = 512;

		private const int SWP_NOSIZE = 1;

		private const int SWP_NOZORDER = 4;

		[DllImport("user32", CharSet = CharSet.Ansi, EntryPoint = "GetWindowLongA", ExactSpelling = true, SetLastError = true)]
		private static extern int GetWindowLong(int hWnd, int nIndex);

		[DllImport("user32", CharSet = CharSet.Ansi, EntryPoint = "SetWindowLongA", ExactSpelling = true, SetLastError = true)]
		private static extern int SetWindowLong(int hWnd, int nIndex, int dwNewLong);

		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		private static extern int SetWindowPos(int hWnd, int hWndInsertAfter, int X, int Y, int cx, int cy, int wFlags);

		public void BorderStyleSunken(int hWnd, bool Undo = false)
		{
			int windowLong = GetWindowLong(hWnd, -20);
			windowLong = ((!Undo) ? ((windowLong | 0x20000) & -513) : (windowLong & -131073));
			SetWindowLong(hWnd, -20, windowLong);
			SetWindowPos(hWnd, 0, 0, 0, 0, 0, 551);
		}

		public void BorderStyleRaised(int hWnd, bool Undo = false)
		{
			int windowLong = GetWindowLong(hWnd, -16);
			windowLong = ((!Undo) ? (windowLong | 0x400000) : (windowLong & -4194305));
			SetWindowLong(hWnd, -16, windowLong);
			SetWindowPos(hWnd, 0, 0, 0, 0, 0, 551);
		}
	}
}
