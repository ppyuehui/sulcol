using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.My.Resources;

namespace Sulzer.Sultech.SultechFramework
{
	public class CUseDotNetErrorProviderStrategy : IErrorHandlerStrategy
	{
		private ErrorProvider mErrorProvider;

		private ErrorProvider mWarningProvider;

		private bool disposedValue;

		private bool HasErrorProvider => mErrorProvider != null;

		private bool HasWarningProvider => mWarningProvider != null;

		public CUseDotNetErrorProviderStrategy()
		{
			disposedValue = false;
		}

		public void Init(ErrorProvider aErrorProvider, ErrorProvider aWarningProvider)
		{
			mErrorProvider = aErrorProvider;
			mWarningProvider = aWarningProvider;
			if (HasWarningProvider)
			{
				mWarningProvider.Icon = Resources.Warning_EP;
			}
			if (HasErrorProvider)
			{
				mErrorProvider.Icon = Resources.Error_EP;
			}
		}

		protected override void Finalize()
		{
			mErrorProvider = null;
			mWarningProvider = null;
			base.Finalize();
		}

		public void Clear()
		{
			if (HasErrorProvider)
			{
				mErrorProvider.Clear();
			}
			if (HasWarningProvider)
			{
				mWarningProvider.Clear();
			}
		}

		void IErrorHandlerStrategy.Clear()
		{
			//ILSpy generated this explicit interface implementation from .override directive in Clear
			this.Clear();
		}

		public void ResetErrors(Control[] aControls)
		{
			if (!Information.IsArray(aControls))
			{
				Interaction.MsgBox("aControls has to be an Array");
			}
			foreach (Control aControl in aControls)
			{
				ResetError(aControl);
			}
		}

		void IErrorHandlerStrategy.ResetErrors(Control[] aControls)
		{
			//ILSpy generated this explicit interface implementation from .override directive in ResetErrors
			this.ResetErrors(aControls);
		}

		private void SetControlVisuals(Control aControl, ErrorState aErrorState)
		{
			if (aErrorState == ErrorState.esError)
			{
				aControl.ForeColor = Color.Red;
				aControl.Font = mdlSupport.ChangeFontstyleBold(aControl.Font, aSetBold: true);
			}
			else
			{
				aControl.ForeColor = Color.Black;
				aControl.Font = mdlSupport.ChangeFontstyleBold(aControl.Font, aSetBold: false);
			}
		}

		public void SetError(Control aControl, string aErrorMessage, ErrorState aValueState)
		{
			SetControlVisuals(aControl, aValueState);
			checked
			{
				if (HasErrorProvider && aValueState == ErrorState.esError)
				{
					mErrorProvider.SetError(aControl, aErrorMessage);
					mErrorProvider.SetIconPadding(aControl, (int)Math.Round((double)(-2 * mErrorProvider.Icon.Width) / 3.0));
				}
				if (HasWarningProvider && aValueState == ErrorState.esWarning)
				{
					mWarningProvider.SetError(aControl, aErrorMessage);
					mWarningProvider.SetIconPadding(aControl, (int)Math.Round((double)(-2 * mWarningProvider.Icon.Width) / 3.0));
				}
				if (aValueState == ErrorState.esNone)
				{
					ResetError(aControl);
				}
			}
		}

		void IErrorHandlerStrategy.SetError(Control aControl, string aErrorMessage, ErrorState aValueState)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetError
			this.SetError(aControl, aErrorMessage, aValueState);
		}

		public void ResetError(Control aControl)
		{
			SetControlVisuals(aControl, ErrorState.esNone);
			if (HasErrorProvider)
			{
				mErrorProvider.SetError(aControl, string.Empty);
			}
		}

		void IErrorHandlerStrategy.ResetError(Control aControl)
		{
			//ILSpy generated this explicit interface implementation from .override directive in ResetError
			this.ResetError(aControl);
		}

		public void SetWarning(Control aControl, string aWarningMessage, ErrorState aValueState)
		{
			if (HasWarningProvider)
			{
				if (aValueState == ErrorState.esNone)
				{
					ResetWarning(aControl);
					return;
				}
				mWarningProvider.SetError(aControl, aWarningMessage);
				mWarningProvider.SetIconPadding(aControl, checked((int)Math.Round((double)(-2 * mWarningProvider.Icon.Width) / 3.0)));
			}
		}

		void IErrorHandlerStrategy.SetWarning(Control aControl, string aWarningMessage, ErrorState aValueState)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetWarning
			this.SetWarning(aControl, aWarningMessage, aValueState);
		}

		public void ResetWarning(Control aControl)
		{
			SetControlVisuals(aControl, ErrorState.esNone);
			if (HasWarningProvider)
			{
				mWarningProvider.SetError(aControl, string.Empty);
			}
		}

		void IErrorHandlerStrategy.ResetWarning(Control aControl)
		{
			//ILSpy generated this explicit interface implementation from .override directive in ResetWarning
			this.ResetWarning(aControl);
		}

		protected virtual void Dispose(bool disposing)
		{
			if (!disposedValue && disposing)
			{
				Clear();
				mErrorProvider = null;
				mWarningProvider = null;
			}
			disposedValue = true;
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in Dispose
			this.Dispose();
		}
	}
}
