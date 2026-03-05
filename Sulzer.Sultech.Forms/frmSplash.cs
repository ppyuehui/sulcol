using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.My;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	internal class frmSplash : Form
	{
		private IContainer components;

		[AccessedThroughProperty("tmrUnload")]
		private Timer _tmrUnload;

		[AccessedThroughProperty("imgSplash")]
		private PictureBox _imgSplash;

		private bool mLoadMain;

		public virtual Timer tmrUnload
		{
			get
			{
				return _tmrUnload;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = tmrUnload_Tick;
				if (_tmrUnload != null)
				{
					_tmrUnload.Tick -= value2;
				}
				_tmrUnload = value;
				if (_tmrUnload != null)
				{
					_tmrUnload.Tick += value2;
				}
			}
		}

		public virtual PictureBox imgSplash
		{
			get
			{
				return _imgSplash;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = imgSplash_Click;
				if (_imgSplash != null)
				{
					_imgSplash.Click -= value2;
				}
				_imgSplash = value;
				if (_imgSplash != null)
				{
					_imgSplash.Click += value2;
				}
			}
		}

		internal bool LoadMain
		{
			get
			{
				return mLoadMain;
			}
			set
			{
				mLoadMain = value;
			}
		}

		[DebuggerNonUserCode]
		protected override void Dispose(bool Disposing)
		{
			if (Disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(Disposing);
		}

		[System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Forms.frmSplash));
			this.tmrUnload = new System.Windows.Forms.Timer(this.components);
			this.imgSplash = new System.Windows.Forms.PictureBox();
			((System.ComponentModel.ISupportInitialize)this.imgSplash).BeginInit();
			this.SuspendLayout();
			this.tmrUnload.Enabled = true;
			this.tmrUnload.Interval = 2000;
			this.imgSplash.Cursor = System.Windows.Forms.Cursors.Default;
			this.imgSplash.Image = (System.Drawing.Image)resources.GetObject("imgSplash.Image");
			System.Drawing.Point point2 = (this.imgSplash.Location = new System.Drawing.Point(160, 80));
			this.imgSplash.Name = "imgSplash";
			System.Drawing.Size size2 = (this.imgSplash.Size = new System.Drawing.Size(476, 336));
			this.imgSplash.TabIndex = 0;
			this.imgSplash.TabStop = false;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			size2 = (this.ClientSize = new System.Drawing.Size(756, 764));
			this.Controls.Add(this.imgSplash);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "frmSplash";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.ShowInTaskbar = false;
			this.Text = "Form2";
			((System.ComponentModel.ISupportInitialize)this.imgSplash).EndInit();
			this.ResumeLayout(false);
		}

		public frmSplash()
		{
			base.FormClosing += frmSplash_FormClosing;
			mLoadMain = false;
			InitializeComponent();
			PictureBox pictureBox = imgSplash;
			Height = pictureBox.Height;
			Width = pictureBox.Width;
			pictureBox.Top = 0;
			pictureBox.Left = 0;
			pictureBox = null;
			StartPosition = FormStartPosition.CenterScreen;
		}

		private void frmSplash_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (e.CloseReason == CloseReason.MdiFormClosing)
			{
				e.Cancel = true;
			}
		}

		private void imgSplash_Click(object eventSender, EventArgs eventArgs)
		{
			tmrUnload.Enabled = false;
			tmrUnload_Tick(tmrUnload, new EventArgs());
		}

		private void tmrUnload_Tick(object eventSender, EventArgs eventArgs)
		{
			Visible = false;
			tmrUnload.Enabled = false;
			tmrUnload.Stop();
			CRegistry aRegistry = new CRegistry("HKCU", "Software\\Sulzer\\" + mdlGLOBAL.APPLICATION_TITLE + "\\" + mdlGLOBAL.APPLICATION_VERSION);
			CPropertyCollection cPropertyCollection = new CPropertyCollection();
			cPropertyCollection.Init(aRegistry, "Options");
			cPropertyCollection.Add("ShowDisclaimer", CProperty.eVisibility.vHidden, "True");
			bool flag = default(bool);
			if (cPropertyCollection.get_Prop("ShowDisclaimer").BooleanValue)
			{
				FormAccess.FormDisclaimer().DialogResult = DialogResult.None;
				DialogResult dialogResult = FormAccess.FormDisclaimer().ShowDialog(this);
				if (FormAccess.FormDisclaimer().agreed)
				{
					flag = true;
					cPropertyCollection.get_Prop("ShowDisclaimer").Value = Conversions.ToString(Value: false);
				}
				else
				{
					ProjectData.EndApp();
				}
			}
			else
			{
				flag = true;
			}
			mLoadMain = flag;
			Hide();
		}

		private void SetRegistryDefaultValues()
		{
			string text = MyProject.Application.Info.DirectoryPath + "\\\\defaults.reg";
			if (File.Exists(text))
			{
				Process process = new Process();
				process.StartInfo.FileName = "regedit /S \"" + text + "\"";
				process.Start();
				process.WaitForExit();
				process.Dispose();
			}
			CRegistry cRegistry = new CRegistry("HKCU", "Software\\Sulzer\\" + mdlGLOBAL.APPLICATION_TITLE);
			string[] array = new string[5] { "6.0", "6.1", "6.2", "6.3", "6.4" };
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				if (cRegistry.HasKey(text2))
				{
					cRegistry.CopyKey(text2, mdlGLOBAL.APPLICATION_VERSION);
				}
			}
		}
	}
}
