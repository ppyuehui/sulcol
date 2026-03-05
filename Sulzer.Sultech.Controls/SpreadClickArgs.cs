using System;

namespace Sulzer.Sultech.Controls
{
	public class SpreadClickArgs : EventArgs
	{
		public readonly int Row;

		public readonly int Col;

		public SpreadClickArgs(int aRow, int aCol)
		{
			Row = aRow;
			Col = aCol;
		}
	}
}
