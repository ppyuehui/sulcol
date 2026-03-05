using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Sulzer.Sultech.Modules
{
	[StandardModule]
	public sealed class ClassExtensions
	{
		public static bool ContainsValue(this string[] aArray, string aValue)
		{
			foreach (string left in aArray)
			{
				if (Operators.CompareString(left, aValue, TextCompare: false) == 0)
				{
					return true;
				}
			}
			return false;
		}

		public static void DisposeIfNotNothing(this IDisposable source)
		{
			source?.Dispose();
		}

		public static bool NotNullOrEmpty(this string source)
		{
			return !string.IsNullOrEmpty(source);
		}

		public static double ToDouble(this string source)
		{
			double result = 0.0;
			double.TryParse(source, out result);
			return result;
		}

		public static double ToDouble(this string source, double aValueOnFail)
		{
			if (!double.TryParse(source, out var result))
			{
				return aValueOnFail;
			}
			return result;
		}
	}
}
