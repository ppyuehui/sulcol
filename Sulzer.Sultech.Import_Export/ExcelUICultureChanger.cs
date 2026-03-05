using System;
using System.Globalization;
using System.Threading;

namespace Sulzer.Sultech.Import_Export
{
	public class ExcelUICultureChanger : IDisposable
	{
		private CultureInfo mOldCulture;

		private bool disposedValue;

		public ExcelUICultureChanger()
		{
			disposedValue = false;
			mOldCulture = Thread.CurrentThread.CurrentCulture;
			Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
		}

		protected virtual void Dispose(bool disposing)
		{
			if (!disposedValue && disposing)
			{
				Thread.CurrentThread.CurrentCulture = mOldCulture;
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
