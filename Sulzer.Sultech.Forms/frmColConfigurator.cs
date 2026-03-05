using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Controls;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.My;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class frmColConfigurator : Form
	{
		private IContainer components;

		[AccessedThroughProperty("ctlControlList")]
		private ctlControlList _ctlControlList;

		[AccessedThroughProperty("ctlColDataSummary")]
		private ctlColDataSummary _ctlColDataSummary;

		[AccessedThroughProperty("StatusStripSection")]
		private StatusStrip _StatusStripSection;

		[AccessedThroughProperty("ToolStripStatusLabelSection")]
		private ToolStripStatusLabel _ToolStripStatusLabelSection;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		private bool mInitializing;

		public virtual ctlControlList ctlControlList
		{
			get
			{
				return _ctlControlList;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ctlControlList.OnCurrentControlChangeEventHandler obj = ctlControlList_OnCurrentControlChange;
				ctlControlList.OnControlsCollectionChangeEventHandler obj2 = ctlControlList_OnControlsCollectionChange;
				if (_ctlControlList != null)
				{
					_ctlControlList.OnCurrentControlChange -= obj;
					_ctlControlList.OnControlsCollectionChange -= obj2;
				}
				_ctlControlList = value;
				if (_ctlControlList != null)
				{
					_ctlControlList.OnCurrentControlChange += obj;
					_ctlControlList.OnControlsCollectionChange += obj2;
				}
			}
		}

		public virtual ctlColDataSummary ctlColDataSummary
		{
			get
			{
				return _ctlColDataSummary;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_ctlColDataSummary = value;
			}
		}

		internal virtual StatusStrip StatusStripSection
		{
			get
			{
				return _StatusStripSection;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_StatusStripSection = value;
			}
		}

		internal virtual ToolStripStatusLabel ToolStripStatusLabelSection
		{
			get
			{
				return _ToolStripStatusLabelSection;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_ToolStripStatusLabelSection = value;
			}
		}

		internal virtual HelpProvider HelpProvider
		{
			get
			{
				return _HelpProvider;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_HelpProvider = value;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sulzer.Sultech.Forms.frmColConfigurator));
			this.StatusStripSection = new System.Windows.Forms.StatusStrip();
			this.ToolStripStatusLabelSection = new System.Windows.Forms.ToolStripStatusLabel();
			this.ctlControlList = new Sulzer.Sultech.Controls.ctlControlList();
			this.ctlColDataSummary = new Sulzer.Sultech.Controls.ctlColDataSummary();
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			this.StatusStripSection.SuspendLayout();
			this.SuspendLayout();
			this.StatusStripSection.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripStatusLabelSection });
			System.Drawing.Point point2 = (this.StatusStripSection.Location = new System.Drawing.Point(0, 444));
			this.StatusStripSection.Name = "StatusStripSection";
			System.Drawing.Size size2 = (this.StatusStripSection.Size = new System.Drawing.Size(792, 22));
			this.StatusStripSection.TabIndex = 3;
			this.StatusStripSection.Text = "StatusStrip";
			this.ToolStripStatusLabelSection.Name = "ToolStripStatusLabelSection";
			size2 = (this.ToolStripStatusLabelSection.Size = new System.Drawing.Size(86, 17));
			this.ToolStripStatusLabelSection.Text = "Current Section:";
			this.ToolStripStatusLabelSection.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.ToolStripStatusLabelSection.ToolTipText = "Shows current section";
			this.ctlControlList.BackColor = System.Drawing.SystemColors.Control;
			this.ctlControlList.Dock = System.Windows.Forms.DockStyle.Fill;
			this.HelpProvider.SetHelpKeyword(this.ctlControlList, "Overview");
			this.HelpProvider.SetHelpNavigator(this.ctlControlList, System.Windows.Forms.HelpNavigator.KeywordIndex);
			point2 = (this.ctlControlList.Location = new System.Drawing.Point(0, 0));
			this.ctlControlList.Name = "ctlControlList";
			this.HelpProvider.SetShowHelp(this.ctlControlList, true);
			size2 = (this.ctlControlList.Size = new System.Drawing.Size(792, 387));
			this.ctlControlList.TabIndex = 2;
			this.ctlColDataSummary.Dock = System.Windows.Forms.DockStyle.Bottom;
			point2 = (this.ctlColDataSummary.Location = new System.Drawing.Point(0, 387));
			this.ctlColDataSummary.Name = "ctlColDataSummary";
			size2 = (this.ctlColDataSummary.Size = new System.Drawing.Size(792, 57));
			this.ctlColDataSummary.TabIndex = 1;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			size2 = (this.ClientSize = new System.Drawing.Size(792, 466));
			this.ControlBox = false;
			this.Controls.Add(this.ctlControlList);
			this.Controls.Add(this.ctlColDataSummary);
			this.Controls.Add(this.StatusStripSection);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			point2 = (this.Location = new System.Drawing.Point(-7, 57));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			size2 = (this.MinimumSize = new System.Drawing.Size(800, 385));
			this.Name = "frmColConfigurator";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Loadings";
			this.StatusStripSection.ResumeLayout(false);
			this.StatusStripSection.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		public frmColConfigurator()
		{
			base.Activated += frmColConfigurator_Activated;
			base.Disposed += frmColConfigurator_Disposed;
			base.FormClosing += frmColConfigurator_FormClosing;
			base.Resize += frmColConfigurator_Resize;
			mInitializing = true;
			mInitializing = true;
			InitializeComponent();
			MdiParent = FormAccess.FormMain();
			Visible = true;
			mInitializing = false;
			HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
		}

		internal new void Show()
		{
			mdlSulcolGlobals.Properties.ReadFormSizeAndPosition(this);
			base.Show();
		}

		public void ClearSections()
		{
			ctlControlList.Clear();
			Application.DoEvents();
			mdlSulcolGlobals.gProject.SectionController.ClearAll();
		}

		public void RefreshAll(bool refreshControls = false, CFluidData newFluidData = null, IGeometry newGeometryData = null, CSection newSection = null)
		{
			//Discarded unreachable code: IL_0072, IL_01cc
			if (ctlControlList.GetEnumerator() == null)
			{
				return;
			}
			if (newFluidData != null)
			{
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = ctlControlList.GetEnumerator();
					while (enumerator.MoveNext())
					{
						IClassWithSection classWithSection = (IClassWithSection)enumerator.Current;
						if (classWithSection.Section.fluidData.Equals(newFluidData))
						{
							CSection section = classWithSection.Section;
							mdlSulcolGlobals.Calculate(section);
						}
					}
				}
				finally
				{
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
			}
			else if (newGeometryData != null)
			{
				IEnumerator enumerator2 = default(IEnumerator);
				try
				{
					enumerator2 = ctlControlList.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						ISulcolControl sulcolControl = (ISulcolControl)enumerator2.Current;
						if (sulcolControl.Section.GeometryData.Equals(newGeometryData))
						{
							CSection section2 = sulcolControl.Section;
							sulcolControl.RefreshGeometryName();
							mdlSulcolGlobals.Calculate(section2);
						}
					}
				}
				finally
				{
					if (enumerator2 is IDisposable)
					{
						(enumerator2 as IDisposable).Dispose();
					}
				}
				if (FormAccess.FormPackingGeomDetails().section != null && FormAccess.FormPackingGeomDetails().section.GeometryData.Equals(newGeometryData))
				{
					FormAccess.FormPackingGeomDetails().FillGeometryCombo();
				}
				if (FormAccess.FormTrayGeomDetails().Section != null && FormAccess.FormTrayGeomDetails().Section.GeometryData.Equals(newGeometryData))
				{
					FormAccess.FormTrayGeomDetails().FillGeometryCombo();
				}
			}
			else if (newSection != null)
			{
				IEnumerator enumerator3 = default(IEnumerator);
				try
				{
					enumerator3 = ctlControlList.GetEnumerator();
					while (enumerator3.MoveNext())
					{
						IClassWithSection classWithSection2 = (IClassWithSection)enumerator3.Current;
						if (classWithSection2.Section.fluidData.Equals(newSection.fluidData) | classWithSection2.Section.GeometryData.Equals(newSection.GeometryData))
						{
							CSection section3 = classWithSection2.Section;
							mdlSulcolGlobals.Calculate(section3);
						}
					}
				}
				finally
				{
					if (enumerator3 is IDisposable)
					{
						(enumerator3 as IDisposable).Dispose();
					}
				}
			}
			else
			{
				IEnumerator enumerator4 = default(IEnumerator);
				try
				{
					enumerator4 = ctlControlList.GetEnumerator();
					while (enumerator4.MoveNext())
					{
						IClassWithSection classWithSection3 = (IClassWithSection)enumerator4.Current;
						CSection section4 = classWithSection3.Section;
						mdlSulcolGlobals.Calculate(section4);
					}
				}
				finally
				{
					if (enumerator4 is IDisposable)
					{
						(enumerator4 as IDisposable).Dispose();
					}
				}
			}
			if (refreshControls)
			{
				IEnumerator enumerator5 = default(IEnumerator);
				try
				{
					enumerator5 = ctlControlList.GetEnumerator();
					while (enumerator5.MoveNext())
					{
						ISulcolControl sulcolControl2 = (ISulcolControl)enumerator5.Current;
						sulcolControl2.RefreshData();
					}
				}
				finally
				{
					if (enumerator5 is IDisposable)
					{
						(enumerator5 as IDisposable).Dispose();
					}
				}
			}
			ctlColDataSummary.CalculateTotalPressureDrop();
			mdlPumparound.CalculateAllPumparounds();
		}

		public void Switch(CSection aSection)
		{
			FormAccess.FormMain().SuspendLayout();
			SuspendLayout();
			string sectionId = aSection.SectionId;
			aSection.SwitchSectiontype();
			mdlSulcolGlobals.gProject.SectionController.SwitchOutSection(aSection, sectionId);
			switch (aSection.SectionType)
			{
			case CSection.eSectionType.stPacking:
			{
				SulcolPacking sulcolPacking = new SulcolPacking();
				sulcolPacking.Section = aSection;
				sulcolPacking.ExTag = aSection.SectionId;
				ctlControlList.Replace(sulcolPacking, aSection.SectionId, sectionId);
				break;
			}
			case CSection.eSectionType.stTRAY:
			{
				SulcolTray sulcolTray = new SulcolTray();
				sulcolTray.Section = aSection;
				sulcolTray.ExTag = aSection.SectionId;
				ctlControlList.Replace(sulcolTray, aSection.SectionId, sectionId);
				break;
			}
			}
			RefreshAll(refreshControls: true);
			RenumerateSections();
			FormAccess.FormMain().ResumeLayout();
			ResumeLayout();
		}

		public void DeleteSection()
		{
			SuspendLayout();
			FormAccess.FormMain().SuspendLayout();
			if (ctlControlList.GetCurrentControl() == null)
			{
				Interaction.MsgBox("No Section to delete!", MsgBoxStyle.Exclamation, MyProject.Application.Info.Title);
			}
			else
			{
				CSection section = ((IClassWithSection)ctlControlList.GetCurrentControl()).Section;
				switch (section.SectionType)
				{
				case CSection.eSectionType.stPacking:
					CFormsFactory.Instance.Remove("frmPackingGeomDetails");
					break;
				case CSection.eSectionType.stTRAY:
					CFormsFactory.Instance.Remove("frmTrayGeomDetails");
					break;
				}
				mdlSulcolGlobals.gProject.SectionController.RemoveSection(section);
				ctlControlList.Remove(section.SectionId);
				RenumerateSections();
			}
			FormAccess.FormMain().ResumeLayout();
			ResumeLayout();
		}

		private void RenumerateSections()
		{
			CFormsFactory.Instance.Remove("frmPackingGeomDetails");
			CFormsFactory.Instance.Remove("frmTrayGeomDetails");
			int num = 0;
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = ctlControlList.ControlColl.GetEnumerator();
				while (enumerator.MoveNext())
				{
					IClassWithSection classWithSection = (IClassWithSection)enumerator.Current;
					num = checked(num + 1);
					classWithSection.SectionNumber = num.ToString();
					classWithSection.Section.SectionNumber = num;
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		public bool AddTray(CSection aSection, bool aInsert = false, bool aRefresh = true)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			SulcolTray sulcolTray = default(SulcolTray);
			int num2 = default(int);
			int num3 = default(int);
			bool flag = default(bool);
			SulcolTray sulcolTray2 = default(SulcolTray);
			SulcolTray sulcolTray3 = default(SulcolTray);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						sulcolTray = new SulcolTray();
						goto IL_0009;
					case 427:
						{
							num2 = num;
							switch (num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0000;
							}
							while (true)
							{
								int num4 = num2 + 1;
								num2 = 0;
								switch (num4)
								{
								case 1:
									break;
								case 2:
									goto IL_0009;
								case 3:
									goto IL_0013;
								case 4:
									goto IL_002b;
								case 6:
									goto IL_0062;
								case 7:
									goto IL_0065;
								case 5:
								case 8:
								case 9:
									goto IL_0080;
								case 10:
									goto IL_0086;
								case 11:
									goto IL_0096;
								case 12:
									goto IL_0098;
								case 13:
									goto IL_00a2;
								case 14:
									goto IL_00a9;
								case 15:
								case 16:
									goto IL_00b7;
								case 17:
									goto end_IL_0000_2;
								case 19:
									num = 19;
									flag = false;
									goto case 20;
								case 20:
									num = 20;
									Information.Err().Raise(Information.Err().Number, Information.Err().Source + ",Couldn't add tray", Information.Err().Description);
									goto case 21;
								case 21:
									num = 21;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 18:
								case 22:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_00b7:
						num = 16;
						ToolStripStatusLabelSection.Text = "Current Section: " + Conversions.ToString(aSection.SectionNumber);
						break;
						IL_0009:
						num = 2;
						sulcolTray.Section = aSection;
						goto IL_0013;
						IL_0013:
						num = 3;
						if (aInsert & (ctlControlList.GetCurrentControl() != null))
						{
							goto IL_002b;
						}
						goto IL_0062;
						IL_002b:
						num = 4;
						sulcolTray2 = (SulcolTray)ctlControlList.InsertBefore(sulcolTray, aSection.SectionId, ((IClassWithSection)ctlControlList.GetCurrentControl()).Section.SectionId);
						goto IL_0080;
						IL_0062:
						num = 6;
						goto IL_0065;
						IL_0065:
						num = 7;
						sulcolTray2 = (SulcolTray)ctlControlList.Add(sulcolTray, aSection.SectionId);
						goto IL_0080;
						IL_0080:
						num = 9;
						sulcolTray3 = sulcolTray2;
						goto IL_0086;
						IL_0086:
						num = 10;
						sulcolTray3.ExTag = aSection.SectionId;
						goto IL_0096;
						IL_0096:
						sulcolTray3 = null;
						goto IL_0098;
						IL_0098:
						num = 12;
						RenumerateSections();
						goto IL_00a2;
						IL_00a2:
						num = 13;
						if (aRefresh)
						{
							goto IL_00a9;
						}
						goto IL_00b7;
						IL_00a9:
						num = 14;
						RefreshAll(refreshControls: true);
						goto IL_00b7;
						end_IL_0000_2:
						break;
					}
					num = 17;
					flag = true;
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 427;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			bool result = flag;
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		public bool AddNewTray(bool aInsert = false)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			CSection cSection = default(CSection);
			int num2 = default(int);
			int num3 = default(int);
			bool flag = default(bool);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						cSection = new CSection();
						goto IL_0009;
					case 357:
						{
							num2 = num;
							switch (num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0000;
							}
							while (true)
							{
								int num4 = num2 + 1;
								num2 = 0;
								switch (num4)
								{
								case 1:
									break;
								case 2:
									goto IL_0009;
								case 3:
									goto IL_0014;
								case 4:
								case 5:
									goto IL_001d;
								case 6:
									goto IL_002a;
								case 7:
									goto IL_0033;
								case 8:
									goto IL_003d;
								case 9:
									goto IL_0043;
								case 11:
									goto IL_0073;
								case 12:
									goto IL_0077;
								case 10:
								case 13:
								case 14:
									goto IL_008c;
								case 15:
									goto IL_009a;
								case 16:
									goto IL_00a0;
								case 17:
									goto IL_00ae;
								case 18:
									goto end_IL_0000_2;
								case 21:
									num = 21;
									flag = false;
									goto case 22;
								case 22:
									num = 22;
									ResumeLayout();
									goto case 23;
								case 23:
									num = 23;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 19:
								case 20:
								case 24:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_00ae:
						num = 17;
						if (!Visible)
						{
							goto end_IL_0000_3;
						}
						break;
						IL_0009:
						num = 2;
						if (Visible)
						{
							goto IL_0014;
						}
						goto IL_001d;
						IL_0014:
						num = 3;
						SuspendLayout();
						goto IL_001d;
						IL_001d:
						num = 5;
						FormAccess.FormMain().SuspendLayout();
						goto IL_002a;
						IL_002a:
						num = 6;
						cSection = new CSection();
						goto IL_0033;
						IL_0033:
						num = 7;
						cSection.Init(CSection.eSectionType.stTRAY);
						goto IL_003d;
						IL_003d:
						num = 8;
						if (aInsert)
						{
							goto IL_0043;
						}
						goto IL_0073;
						IL_0043:
						num = 9;
						mdlSulcolGlobals.gProject.SectionController.InsertSectionBefore(cSection, ((IClassWithSection)ctlControlList.GetCurrentControl()).Section.SectionId);
						goto IL_008c;
						IL_0073:
						num = 11;
						goto IL_0077;
						IL_0077:
						num = 12;
						mdlSulcolGlobals.gProject.SectionController.AddSection(cSection);
						goto IL_008c;
						IL_008c:
						num = 14;
						AddTray(cSection, aInsert);
						goto IL_009a;
						IL_009a:
						num = 15;
						flag = true;
						goto IL_00a0;
						IL_00a0:
						num = 16;
						FormAccess.FormMain().ResumeLayout();
						goto IL_00ae;
						end_IL_0000_2:
						break;
					}
					num = 18;
					ResumeLayout();
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 357;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			bool result = flag;
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		public bool AddPacking(CSection aSection, bool aInsert = false, bool aRefresh = true)
		{
			SulcolPacking sulcolPacking = new SulcolPacking();
			sulcolPacking.Section = aSection;
			ISulcolControl sulcolControl = ((!(aInsert & (ctlControlList.GetCurrentControl() != null))) ? ((ISulcolControl)ctlControlList.Add(sulcolPacking, aSection.SectionId)) : ((ISulcolControl)ctlControlList.InsertBefore(sulcolPacking, aSection.SectionId, ((IClassWithSection)ctlControlList.GetCurrentControl()).Section.SectionId)));
			ISulcolControl sulcolControl2 = sulcolControl;
			sulcolControl2.ExTag = aSection.SectionId;
			sulcolControl2 = null;
			RenumerateSections();
			if (aRefresh)
			{
				RefreshAll(refreshControls: true);
			}
			ToolStripStatusLabelSection.Text = "Current Section: " + Conversions.ToString(aSection.SectionNumber);
			return true;
		}

		public bool AddNewPacking(bool aInsert = false)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			CSection cSection = default(CSection);
			int num2 = default(int);
			int num3 = default(int);
			bool flag = default(bool);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						cSection = new CSection();
						goto IL_0009;
					case 417:
						{
							num2 = num;
							switch (num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0000;
							}
							while (true)
							{
								int num4 = num2 + 1;
								num2 = 0;
								switch (num4)
								{
								case 1:
									break;
								case 2:
									goto IL_0009;
								case 3:
									goto IL_0014;
								case 4:
								case 5:
									goto IL_001d;
								case 6:
									goto IL_002a;
								case 7:
									goto IL_0033;
								case 8:
									goto IL_003d;
								case 9:
									goto IL_0043;
								case 11:
									goto IL_0073;
								case 12:
									goto IL_0077;
								case 10:
								case 13:
								case 14:
									goto IL_008c;
								case 15:
									goto IL_009a;
								case 16:
									goto IL_00a0;
								case 17:
									goto IL_00ae;
								case 18:
									goto end_IL_0000_2;
								case 21:
									num = 21;
									flag = false;
									goto case 22;
								case 22:
									num = 22;
									ResumeLayout();
									goto case 23;
								case 23:
									num = 23;
									Information.Err().Raise(Information.Err().Number, Information.Err().Source + ",Couldn't add package", Information.Err().Description);
									goto case 24;
								case 24:
									num = 24;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 19:
								case 20:
								case 25:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_00ae:
						num = 17;
						if (!Visible)
						{
							goto end_IL_0000_3;
						}
						break;
						IL_0009:
						num = 2;
						if (Visible)
						{
							goto IL_0014;
						}
						goto IL_001d;
						IL_0014:
						num = 3;
						SuspendLayout();
						goto IL_001d;
						IL_001d:
						num = 5;
						FormAccess.FormMain().SuspendLayout();
						goto IL_002a;
						IL_002a:
						num = 6;
						cSection = new CSection();
						goto IL_0033;
						IL_0033:
						num = 7;
						cSection.Init(CSection.eSectionType.stPacking);
						goto IL_003d;
						IL_003d:
						num = 8;
						if (aInsert)
						{
							goto IL_0043;
						}
						goto IL_0073;
						IL_0043:
						num = 9;
						mdlSulcolGlobals.gProject.SectionController.InsertSectionBefore(cSection, ((IClassWithSection)ctlControlList.GetCurrentControl()).Section.SectionId);
						goto IL_008c;
						IL_0073:
						num = 11;
						goto IL_0077;
						IL_0077:
						num = 12;
						mdlSulcolGlobals.gProject.SectionController.AddSection(cSection);
						goto IL_008c;
						IL_008c:
						num = 14;
						AddPacking(cSection, aInsert);
						goto IL_009a;
						IL_009a:
						num = 15;
						flag = true;
						goto IL_00a0;
						IL_00a0:
						num = 16;
						FormAccess.FormMain().ResumeLayout();
						goto IL_00ae;
						end_IL_0000_2:
						break;
					}
					num = 18;
					ResumeLayout();
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 417;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			bool result = flag;
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		public void SetFormTitle()
		{
			Text = "Loadings";
			if (Strings.Len(mdlSulcolGlobals.gProject.FileName) != 0)
			{
				Text = Conversions.ToString(Operators.ConcatenateObject(string.Concat(Text + " - ", mdlSulcolGlobals.gProject.FileName), Interaction.IIf(mdlSulcolGlobals.gProject.Zipped, " (zipped)", "")));
			}
		}

		private void ctlControlList_OnControlsCollectionChange(object Sender, EventArgs e)
		{
			ctlColDataSummary.CalculateTotalPressureDrop();
		}

		private void ctlControlList_OnCurrentControlChange(object Sender, ctlControlList.OnCurrentControlChangeEventArgs e)
		{
			if (e.CurrentControl == null)
			{
				ToolStripStatusLabelSection.Text = "No section choosen";
			}
			else
			{
				ToolStripStatusLabelSection.Text = "Current Section: " + Conversions.ToString(((IClassWithSection)e.CurrentControl).Section.SectionNumber);
			}
		}

		private void frmColConfigurator_Activated(object eventSender, EventArgs eventArgs)
		{
			ctlColDataSummary.CalculateTotalPressureDrop();
			if (ctlControlList.GetCurrentControl() != null)
			{
				ctlControlList.GetCurrentControl().Focus();
			}
		}

		private void frmColConfigurator_Disposed(object sender, EventArgs e)
		{
			ctlControlList.Unload();
		}

		private void frmColConfigurator_FormClosing(object eventSender, FormClosingEventArgs eventArgs)
		{
			mdlSulcolGlobals.Properties.StoreFormSizeAndPosition(this);
			if (eventArgs.CloseReason == CloseReason.MdiFormClosing)
			{
				eventArgs.Cancel = true;
			}
			else
			{
				ctlControlList.Unload();
			}
		}

		private void frmColConfigurator_Resize(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing && !((WindowState == FormWindowState.Minimized) | (WindowState == FormWindowState.Maximized)))
			{
				ctlColDataSummary.Width = 415;
			}
		}
	}
}
