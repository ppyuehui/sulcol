using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Sulzer.Sultech.SultechFramework.Test
{
	[DesignerGenerated]
	public class frmFormsFactoryTest : Form
	{
		private IContainer components;

		private string mTestValue;

		public string TestValue
		{
			get
			{
				return mTestValue;
			}
			set
			{
				mTestValue = value;
			}
		}

		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && components != null)
				{
					components.Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		[System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Text = "frmFormsFactoryTest";
		}

		public frmFormsFactoryTest()
		{
			InitializeComponent();
			mTestValue = "Created";
		}
	}
}
