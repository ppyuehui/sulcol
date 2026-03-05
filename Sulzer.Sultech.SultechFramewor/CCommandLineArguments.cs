using System;
using Microsoft.VisualBasic;

namespace Sulzer.Sultech.SultechFramework
{
	public class CCommandLineArguments
	{
		private string[] mArguments;

		public short Count => checked((short)(Information.UBound(mArguments) + 1));

		public string this[short Index] => mArguments[Index];

		public CCommandLineArguments()
		{
			mArguments = Interaction.Command().Split(new string[1] { ";" }, StringSplitOptions.RemoveEmptyEntries);
		}
	}
}
