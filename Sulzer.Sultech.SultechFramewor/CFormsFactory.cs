using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Sulzer.Sultech.SultechFramework
{
	public class CFormsFactory
	{
		private static CFormsFactory mInstance;

		private readonly Dictionary<string, Form> mForms;

		private const string DEFAULT_FORMS_NAMESPACE = "Sulzer.Sultech.Forms";

		public static CFormsFactory Instance
		{
			get
			{
				if (mInstance == null)
				{
					mInstance = new CFormsFactory();
				}
				return mInstance;
			}
		}

		public Form this[string aKey] => this[aKey, "Sulzer.Sultech.Forms"];

		public Dictionary<string, Form> Forms => mForms;

		public Form this[string aKey, string aNamespace]
		{
			get
			{
				try
				{
					if (!mForms.ContainsKey(aKey.ToUpper()))
					{
						AddNewForm(aKey, aNamespace);
					}
					else if (mForms[aKey.ToUpper()].IsDisposed)
					{
						Remove(aKey);
						AddNewForm(aKey, aNamespace);
					}
					return mForms[aKey.ToUpper()];
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					string text = string.Empty;
					string text2 = string.Empty;
					if (ex2.InnerException != null)
					{
						text = ex2.InnerException.Message;
						text2 = ex2.InnerException.StackTrace;
					}
					MessageBox.Show($"The form '{aKey}' could not be generated.\r\nError: '{ex2.Message}'\r\nInner Message: '{text}'\r\nStack Trace: \r\n{text2}", "Cannot generate form", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					ProjectData.ClearProjectError();
				}
				return null;
			}
		}

		public int Count => mForms.Count;

		internal CFormsFactory()
		{
			mForms = new Dictionary<string, Form>();
		}

		private void AddNewForm(string aKey, string aNamespace)
		{
			mForms.Add(aKey.ToUpper(), (Form)Activator.CreateInstance(Assembly.GetExecutingAssembly().GetType(aNamespace + "." + aKey, throwOnError: true, ignoreCase: true)));
		}

		public void Remove(string aKey)
		{
			if (mForms.ContainsKey(aKey.ToUpper()))
			{
				if (!mForms[aKey.ToUpper()].IsDisposed)
				{
					mForms[aKey.ToUpper()].Close();
					mForms[aKey.ToUpper()].Dispose();
				}
				mForms[aKey.ToUpper()] = null;
			}
			mForms.Remove(aKey.ToUpper());
		}

		public void Clear()
		{
			foreach (Form value in mForms.Values)
			{
				if (!value.IsDisposed)
				{
					value.Close();
					value.Dispose();
					Form current = null;
				}
			}
			mForms.Clear();
		}

		public bool Contains(string aForm)
		{
			return mForms.ContainsKey(aForm.ToUpper());
		}
	}
}
