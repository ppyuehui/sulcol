using System;
using System.Windows.Forms;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Interfaces
{
	public interface IErrorHandlerStrategy : IDisposable
	{
		void ResetErrors(Control[] aControls);

		void Clear();

		void SetError(Control aControl, string aErrorMessage, ErrorState aValueState);

		void SetWarning(Control aControl, string aWarningMessage, ErrorState aValueState);

		void ResetError(Control aControl);

		void ResetWarning(Control aControl);
	}
}
