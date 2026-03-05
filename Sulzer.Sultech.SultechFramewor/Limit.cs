using Microsoft.VisualBasic.CompilerServices;

namespace Sulzer.Sultech.SultechFramework
{
	[StandardModule]
	public sealed class Limit
	{
		private const double cGREATER_ZERO = 1E-38;

		public static double BIGGEST_DOUBLE_VALUE => double.MaxValue;

		public static double SMALLEST_DOUBLE_VALUE => double.MinValue;

		public static double GREATER_ZERO => 1E-38;

		public static double CALCULATED => 0.0;
	}
}
