using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;

namespace Sulzer.Sultech.SultechFramework
{
	public class CGUIValueConnector : IDisposable
	{
		private CBoolValue mChangeValue;

		private PictureBox mCommandButton;

		private Control mTrueControl;

		private Control mFalseControl;

		private string mButtonName;

		private ToolTip mToolTip;

		public void Init(CBoolValue aChangeValue, Control aTrueGuiValue, Control aFalseGuiValue)
		{
			try
			{
				if (mChangeValue != null)
				{
					mChangeValue.Changed -= mChangeValue_Changed;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			mChangeValue = aChangeValue;
			mTrueControl = aTrueGuiValue;
			mFalseControl = aFalseGuiValue;
			mChangeValue.Changed += mChangeValue_Changed;
			mChangeValue_Changed(mChangeValue, new ValueChangedEventArgs<bool>(aOldRawValue: false));
		}

		public void Dispose()
		{
			RemoveEventhandler();
			if (mCommandButton != null && mTrueControl.FindForm() != null)
			{
				mTrueControl.FindForm().Controls.RemoveByKey(mButtonName);
			}
			mChangeValue = null;
			mTrueControl = null;
			mFalseControl = null;
			mCommandButton.Image = null;
			mCommandButton = null;
			ClassExtensions.DisposeIfNotNothing(mToolTip);
			mToolTip = null;
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in Dispose
			this.Dispose();
		}

		private void RemoveEventhandler()
		{
			try
			{
				if (mChangeValue != null)
				{
					mChangeValue.Changed -= mChangeValue_Changed;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			try
			{
				if (mCommandButton != null)
				{
					mCommandButton.Click -= mCommandButtom_Click;
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
		}

		private void mChangeValue_Changed(object aSender, ValueChangedEventArgs<bool> aEventArgs)
		{
			string format = "CGuiValueConnector_mChangeValue_Changed called with {0} missing";
			if (mTrueControl == null && mFalseControl == null && mCommandButton == null)
			{
				throw new ApplicationException(string.Format(format, "mCommandButton, mTrueControl and mFalseControl"));
			}
			if (mCommandButton == null)
			{
				mButtonName = "cmdChange_" + CProject.KeyProvider.GetNewKey(mTrueControl.Name);
				mCommandButton = new PictureBox();
				mCommandButton.Name = mButtonName;
				mCommandButton.Click += mCommandButtom_Click;
				mTrueControl.Parent.Controls.Add(mCommandButton);
				PictureBox pictureBox = mCommandButton;
				pictureBox.BorderStyle = BorderStyle.Fixed3D;
				pictureBox.BackColor = ColorTranslator.FromOle(8438015);
				mToolTip.SetToolTip(mCommandButton, "Set field as input");
				pictureBox.Width = 9;
				pictureBox.Height = 9;
				pictureBox = null;
			}
			SetControlEnabled((TextBox)mTrueControl, mChangeValue.RawValue);
			SetControlEnabled((TextBox)mFalseControl, !mChangeValue.RawValue);
			PictureBox pictureBox2 = mCommandButton;
			pictureBox2.Visible = true;
			pictureBox2.BringToFront();
			pictureBox2 = null;
		}

		private void SetControlEnabled(TextBox aControl, bool aEnabled)
		{
			TextBox textBox = aControl;
			textBox.BackColor = (Color)Interaction.IIf(aEnabled, Color.FromKnownColor(KnownColor.Window), Color.FromArgb(255, 255, 192));
			textBox.ReadOnly = !aEnabled;
			textBox.TabStop = aEnabled;
			textBox = null;
			checked
			{
				if (!aEnabled)
				{
					PictureBox pictureBox = mCommandButton;
					if (aControl.Parent != null)
					{
						pictureBox.Parent = aControl.Parent;
					}
					pictureBox.Top = aControl.Bottom - mCommandButton.Height;
					pictureBox.Left = aControl.Right - mCommandButton.Width;
					pictureBox = null;
				}
			}
		}

		private void mCommandButtom_Click(object eventSender, EventArgs eventArgs)
		{
			mChangeValue.RawValue = !mChangeValue.RawValue;
		}

		public CGUIValueConnector()
		{
			mToolTip = new ToolTip();
		}
	}
}
