using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class frmCalculateVaporDensity : Form
	{
		private IContainer components;

		[AccessedThroughProperty("cmdCancel")]
		private Button _cmdCancel;

		[AccessedThroughProperty("cmdAccept")]
		private Button _cmdAccept;

		[AccessedThroughProperty("comp_txt")]
		private TextBox _comp_txt;

		[AccessedThroughProperty("temp_txt")]
		private TextBox _temp_txt;

		[AccessedThroughProperty("press_txt")]
		private TextBox _press_txt;

		[AccessedThroughProperty("mweight_txt")]
		private TextBox _mweight_txt;

		[AccessedThroughProperty("rhoG_txt")]
		private Label _rhoG_txt;

		[AccessedThroughProperty("dens_unit")]
		private Label _dens_unit;

		[AccessedThroughProperty("Label9")]
		private Label _Label9;

		[AccessedThroughProperty("Label7")]
		private Label _Label7;

		[AccessedThroughProperty("temp_unit")]
		private Label _temp_unit;

		[AccessedThroughProperty("Label5")]
		private Label _Label5;

		[AccessedThroughProperty("press_unit")]
		private Label _press_unit;

		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		[AccessedThroughProperty("mweight_unit")]
		private Label _mweight_unit;

		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		private double DENS;

		private CUnitTypeModel mUnitTypeModel;

		private TextBox mResultTextBox;

		[SpecialName]
		private bool _0024STATIC_0024ValidateInput_00242002_0024inFunction;

		[SpecialName]
		private bool _0024STATIC_0024calc_vap_dens_00242001_0024inFunction;

		public virtual Button cmdCancel
		{
			get
			{
				return _cmdCancel;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdCancel_Click;
				if (_cmdCancel != null)
				{
					_cmdCancel.Click -= value2;
				}
				_cmdCancel = value;
				if (_cmdCancel != null)
				{
					_cmdCancel.Click += value2;
				}
			}
		}

		public virtual Button cmdAccept
		{
			get
			{
				return _cmdAccept;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdAccept_Click;
				if (_cmdAccept != null)
				{
					_cmdAccept.Click -= value2;
				}
				_cmdAccept = value;
				if (_cmdAccept != null)
				{
					_cmdAccept.Click += value2;
				}
			}
		}

		public virtual TextBox comp_txt
		{
			get
			{
				return _comp_txt;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = comp_txt_Leave;
				KeyEventHandler value3 = comp_txt_KeyDown;
				EventHandler value4 = comp_txt_Enter;
				if (_comp_txt != null)
				{
					_comp_txt.Leave -= value2;
					_comp_txt.KeyDown -= value3;
					_comp_txt.Enter -= value4;
				}
				_comp_txt = value;
				if (_comp_txt != null)
				{
					_comp_txt.Leave += value2;
					_comp_txt.KeyDown += value3;
					_comp_txt.Enter += value4;
				}
			}
		}

		public virtual TextBox temp_txt
		{
			get
			{
				return _temp_txt;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = temp_txt_Leave;
				KeyEventHandler value3 = temp_txt_KeyDown;
				EventHandler value4 = comp_txt_Enter;
				if (_temp_txt != null)
				{
					_temp_txt.Leave -= value2;
					_temp_txt.KeyDown -= value3;
					_temp_txt.Enter -= value4;
				}
				_temp_txt = value;
				if (_temp_txt != null)
				{
					_temp_txt.Leave += value2;
					_temp_txt.KeyDown += value3;
					_temp_txt.Enter += value4;
				}
			}
		}

		public virtual TextBox press_txt
		{
			get
			{
				return _press_txt;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = press_txt_Leave;
				KeyEventHandler value3 = press_txt_KeyDown;
				EventHandler value4 = comp_txt_Enter;
				if (_press_txt != null)
				{
					_press_txt.Leave -= value2;
					_press_txt.KeyDown -= value3;
					_press_txt.Enter -= value4;
				}
				_press_txt = value;
				if (_press_txt != null)
				{
					_press_txt.Leave += value2;
					_press_txt.KeyDown += value3;
					_press_txt.Enter += value4;
				}
			}
		}

		public virtual TextBox mweight_txt
		{
			get
			{
				return _mweight_txt;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = mweight_txt_Leave;
				KeyEventHandler value3 = mweight_txt_KeyDown;
				EventHandler value4 = comp_txt_Enter;
				if (_mweight_txt != null)
				{
					_mweight_txt.Leave -= value2;
					_mweight_txt.KeyDown -= value3;
					_mweight_txt.Enter -= value4;
				}
				_mweight_txt = value;
				if (_mweight_txt != null)
				{
					_mweight_txt.Leave += value2;
					_mweight_txt.KeyDown += value3;
					_mweight_txt.Enter += value4;
				}
			}
		}

		public virtual Label rhoG_txt
		{
			get
			{
				return _rhoG_txt;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_rhoG_txt = value;
			}
		}

		public virtual Label dens_unit
		{
			get
			{
				return _dens_unit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_dens_unit = value;
			}
		}

		public virtual Label Label9
		{
			get
			{
				return _Label9;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label9 = value;
			}
		}

		public virtual Label Label7
		{
			get
			{
				return _Label7;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label7 = value;
			}
		}

		public virtual Label temp_unit
		{
			get
			{
				return _temp_unit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_temp_unit = value;
			}
		}

		public virtual Label Label5
		{
			get
			{
				return _Label5;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label5 = value;
			}
		}

		public virtual Label press_unit
		{
			get
			{
				return _press_unit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_press_unit = value;
			}
		}

		public virtual Label Label3
		{
			get
			{
				return _Label3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label3 = value;
			}
		}

		public virtual Label mweight_unit
		{
			get
			{
				return _mweight_unit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_mweight_unit = value;
			}
		}

		public virtual Label Label1
		{
			get
			{
				return _Label1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Label1 = value;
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

		public TextBox ResultTextBox
		{
			set
			{
				mResultTextBox = value;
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
			this.cmdCancel = new System.Windows.Forms.Button();
			this.cmdAccept = new System.Windows.Forms.Button();
			this.comp_txt = new System.Windows.Forms.TextBox();
			this.temp_txt = new System.Windows.Forms.TextBox();
			this.press_txt = new System.Windows.Forms.TextBox();
			this.mweight_txt = new System.Windows.Forms.TextBox();
			this.rhoG_txt = new System.Windows.Forms.Label();
			this.dens_unit = new System.Windows.Forms.Label();
			this.Label9 = new System.Windows.Forms.Label();
			this.Label7 = new System.Windows.Forms.Label();
			this.temp_unit = new System.Windows.Forms.Label();
			this.Label5 = new System.Windows.Forms.Label();
			this.press_unit = new System.Windows.Forms.Label();
			this.Label3 = new System.Windows.Forms.Label();
			this.mweight_unit = new System.Windows.Forms.Label();
			this.Label1 = new System.Windows.Forms.Label();
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			this.SuspendLayout();
			this.cmdCancel.BackColor = System.Drawing.SystemColors.Control;
			this.cmdCancel.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.cmdCancel.ForeColor = System.Drawing.SystemColors.ControlText;
			System.Drawing.Point point2 = (this.cmdCancel.Location = new System.Drawing.Point(186, 164));
			this.cmdCancel.Name = "cmdCancel";
			this.cmdCancel.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.cmdCancel.Size = new System.Drawing.Size(75, 20));
			this.cmdCancel.TabIndex = 15;
			this.cmdCancel.Text = "Cancel";
			this.cmdCancel.UseVisualStyleBackColor = false;
			this.cmdAccept.BackColor = System.Drawing.SystemColors.Control;
			this.cmdAccept.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdAccept.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdAccept.Location = new System.Drawing.Point(100, 164));
			this.cmdAccept.Name = "cmdAccept";
			this.cmdAccept.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdAccept.Size = new System.Drawing.Size(75, 20));
			this.cmdAccept.TabIndex = 14;
			this.cmdAccept.Text = "Accept";
			this.cmdAccept.UseVisualStyleBackColor = false;
			this.comp_txt.AcceptsReturn = true;
			this.comp_txt.BackColor = System.Drawing.SystemColors.Window;
			this.comp_txt.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.comp_txt.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.comp_txt.Location = new System.Drawing.Point(170, 96));
			this.comp_txt.MaxLength = 8;
			this.comp_txt.Name = "comp_txt";
			this.comp_txt.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.comp_txt.Size = new System.Drawing.Size(84, 20));
			this.comp_txt.TabIndex = 10;
			this.comp_txt.Text = "1";
			this.temp_txt.AcceptsReturn = true;
			this.temp_txt.BackColor = System.Drawing.SystemColors.Window;
			this.temp_txt.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.temp_txt.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.temp_txt.Location = new System.Drawing.Point(170, 68));
			this.temp_txt.MaxLength = 8;
			this.temp_txt.Name = "temp_txt";
			this.temp_txt.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.temp_txt.Size = new System.Drawing.Size(84, 20));
			this.temp_txt.TabIndex = 8;
			this.press_txt.AcceptsReturn = true;
			this.press_txt.BackColor = System.Drawing.SystemColors.Window;
			this.press_txt.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.press_txt.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.press_txt.Location = new System.Drawing.Point(170, 39));
			this.press_txt.MaxLength = 8;
			this.press_txt.Name = "press_txt";
			this.press_txt.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.press_txt.Size = new System.Drawing.Size(84, 20));
			this.press_txt.TabIndex = 5;
			this.mweight_txt.AcceptsReturn = true;
			this.mweight_txt.BackColor = System.Drawing.SystemColors.Window;
			this.mweight_txt.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.mweight_txt.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.mweight_txt.Location = new System.Drawing.Point(170, 10));
			this.mweight_txt.MaxLength = 8;
			this.mweight_txt.Name = "mweight_txt";
			this.mweight_txt.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.mweight_txt.Size = new System.Drawing.Size(84, 20));
			this.mweight_txt.TabIndex = 2;
			this.rhoG_txt.BackColor = System.Drawing.SystemColors.Control;
			this.rhoG_txt.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.rhoG_txt.Cursor = System.Windows.Forms.Cursors.Default;
			this.rhoG_txt.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.rhoG_txt.Location = new System.Drawing.Point(170, 125));
			this.rhoG_txt.Name = "rhoG_txt";
			this.rhoG_txt.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.rhoG_txt.Size = new System.Drawing.Size(84, 20));
			this.rhoG_txt.TabIndex = 13;
			this.dens_unit.AutoSize = true;
			this.dens_unit.BackColor = System.Drawing.SystemColors.Control;
			this.dens_unit.Cursor = System.Windows.Forms.Cursors.Default;
			this.dens_unit.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.dens_unit.Location = new System.Drawing.Point(109, 128));
			this.dens_unit.Name = "dens_unit";
			this.dens_unit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.dens_unit.Size = new System.Drawing.Size(50, 13));
			this.dens_unit.TabIndex = 12;
			this.dens_unit.Text = "(kg/m^3)";
			this.Label9.AutoSize = true;
			this.Label9.BackColor = System.Drawing.SystemColors.Control;
			this.Label9.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label9.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label9.Location = new System.Drawing.Point(13, 128));
			this.Label9.Name = "Label9";
			this.Label9.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label9.Size = new System.Drawing.Size(77, 13));
			this.Label9.TabIndex = 11;
			this.Label9.Text = "Vapour density";
			this.Label7.AutoSize = true;
			this.Label7.BackColor = System.Drawing.SystemColors.Control;
			this.Label7.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label7.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label7.Location = new System.Drawing.Point(13, 100));
			this.Label7.Name = "Label7";
			this.Label7.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label7.Size = new System.Drawing.Size(97, 13));
			this.Label7.TabIndex = 9;
			this.Label7.Text = "Compression factor";
			this.temp_unit.AutoSize = true;
			this.temp_unit.BackColor = System.Drawing.SystemColors.Control;
			this.temp_unit.Cursor = System.Windows.Forms.Cursors.Default;
			this.temp_unit.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.temp_unit.Location = new System.Drawing.Point(109, 71));
			this.temp_unit.Name = "temp_unit";
			this.temp_unit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.temp_unit.Size = new System.Drawing.Size(24, 13));
			this.temp_unit.TabIndex = 7;
			this.temp_unit.Text = "(°C)";
			this.Label5.AutoSize = true;
			this.Label5.BackColor = System.Drawing.SystemColors.Control;
			this.Label5.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label5.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label5.Location = new System.Drawing.Point(13, 71));
			this.Label5.Name = "Label5";
			this.Label5.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label5.Size = new System.Drawing.Size(67, 13));
			this.Label5.TabIndex = 6;
			this.Label5.Text = "Temperature";
			this.press_unit.AutoSize = true;
			this.press_unit.BackColor = System.Drawing.SystemColors.Control;
			this.press_unit.Cursor = System.Windows.Forms.Cursors.Default;
			this.press_unit.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.press_unit.Location = new System.Drawing.Point(109, 42));
			this.press_unit.Name = "press_unit";
			this.press_unit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.press_unit.Size = new System.Drawing.Size(36, 13));
			this.press_unit.TabIndex = 4;
			this.press_unit.Text = "(mbar)";
			this.Label3.AutoSize = true;
			this.Label3.BackColor = System.Drawing.SystemColors.Control;
			this.Label3.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label3.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label3.Location = new System.Drawing.Point(13, 42));
			this.Label3.Name = "Label3";
			this.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label3.Size = new System.Drawing.Size(48, 13));
			this.Label3.TabIndex = 3;
			this.Label3.Text = "Pressure";
			this.mweight_unit.AutoSize = true;
			this.mweight_unit.BackColor = System.Drawing.SystemColors.Control;
			this.mweight_unit.Cursor = System.Windows.Forms.Cursors.Default;
			this.mweight_unit.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.mweight_unit.Location = new System.Drawing.Point(109, 13));
			this.mweight_unit.Name = "mweight_unit";
			this.mweight_unit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.mweight_unit.Size = new System.Drawing.Size(52, 13));
			this.mweight_unit.TabIndex = 1;
			this.mweight_unit.Text = "(kg/kmol)";
			this.Label1.AutoSize = true;
			this.Label1.BackColor = System.Drawing.SystemColors.Control;
			this.Label1.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label1.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Label1.Location = new System.Drawing.Point(13, 13));
			this.Label1.Name = "Label1";
			this.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label1.Size = new System.Drawing.Size(87, 13));
			this.Label1.TabIndex = 0;
			this.Label1.Text = "Molecular weight";
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			this.CancelButton = this.cmdCancel;
			size2 = (this.ClientSize = new System.Drawing.Size(271, 190));
			this.ControlBox = false;
			this.Controls.Add(this.cmdCancel);
			this.Controls.Add(this.cmdAccept);
			this.Controls.Add(this.comp_txt);
			this.Controls.Add(this.temp_txt);
			this.Controls.Add(this.press_txt);
			this.Controls.Add(this.mweight_txt);
			this.Controls.Add(this.rhoG_txt);
			this.Controls.Add(this.dens_unit);
			this.Controls.Add(this.Label9);
			this.Controls.Add(this.Label7);
			this.Controls.Add(this.temp_unit);
			this.Controls.Add(this.Label5);
			this.Controls.Add(this.press_unit);
			this.Controls.Add(this.Label3);
			this.Controls.Add(this.mweight_unit);
			this.Controls.Add(this.Label1);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			point2 = (this.Location = new System.Drawing.Point(66, 174));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmCalculateVaporDensity";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.ShowInTaskbar = false;
			this.Text = "Calculate Vapour Density";
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		private double FNVAPDENS(double MOLW, double PRESS, double TEMP, double Z)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			double num5 = default(double);
			int num2 = default(int);
			int num3 = default(int);
			double num6 = default(double);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						num5 = 8.3144;
						break;
					case 115:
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
									goto end_IL_0000_2;
								case 3:
									num = 3;
									modErrorHandling.ErrorHandler("calc.fnvapdens");
									goto case 4;
								case 4:
									num = 4;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 5:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						end_IL_0000_2:
						break;
					}
					num = 2;
					num6 = 0.1 * MOLW * PRESS / (Z * num5 * TEMP);
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 115;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			double result = num6;
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		private bool ValidateInput()
		{
			bool result = default(bool);
			if (!_0024STATIC_0024ValidateInput_00242002_0024inFunction)
			{
				_0024STATIC_0024ValidateInput_00242002_0024inFunction = true;
				result = true;
				if ((Strings.Len(mweight_txt.Text) != 0) & !mdlSupport.IsReallyNumeric(mweight_txt.Text))
				{
					modErrorHandling.AlertBox(modErrorHandling.TMessageClass.APP_ERROR, "Value is not numeric!", (string[])null);
					mdlSupport.MarkAndFocus(mweight_txt);
					result = false;
				}
				else if ((Strings.Len(press_txt.Text) != 0) & !mdlSupport.IsReallyNumeric(press_txt.Text))
				{
					modErrorHandling.AlertBox(modErrorHandling.TMessageClass.APP_ERROR, "Value is not numeric!", (string[])null);
					mdlSupport.MarkAndFocus(press_txt);
					result = false;
				}
				else if ((Strings.Len(temp_txt.Text) != 0) & !mdlSupport.IsReallyNumeric(temp_txt.Text))
				{
					modErrorHandling.AlertBox(modErrorHandling.TMessageClass.APP_ERROR, "Value is not numeric!", (string[])null);
					mdlSupport.MarkAndFocus(temp_txt);
					result = false;
				}
				else if ((Strings.Len(comp_txt.Text) != 0) & !mdlSupport.IsReallyNumeric(comp_txt.Text))
				{
					modErrorHandling.AlertBox(modErrorHandling.TMessageClass.APP_ERROR, "Value is not numeric!", (string[])null);
					mdlSupport.MarkAndFocus(comp_txt);
					result = false;
				}
				Application.DoEvents();
				_0024STATIC_0024ValidateInput_00242002_0024inFunction = false;
			}
			return result;
		}

		private void calc_vap_dens()
		{
			if (_0024STATIC_0024calc_vap_dens_00242001_0024inFunction)
			{
				return;
			}
			_0024STATIC_0024calc_vap_dens_00242001_0024inFunction = true;
			try
			{
				double.TryParse(mweight_txt.Text, out var result);
				double.TryParse(press_txt.Text, out var result2);
				double.TryParse(temp_txt.Text, out var result3);
				double.TryParse(comp_txt.Text, out var result4);
				double num;
				if (mUnitTypeModel.unitType != mdlSulcolGlobals.UnitType.US)
				{
					result3 += 273.15;
					num = 1.0;
				}
				else
				{
					result2 = result2 * 4.0 / 3.0;
					result3 = 5.0 / 9.0 * (result3 - 32.0) + 273.15;
					num = 16.01848396;
				}
				if ((result <= 1.0) & (Strings.Len(mweight_txt.Text) != 0))
				{
					Interaction.MsgBox("Can not calculate vapor density.\r\nMolecular weight must be > 1", MsgBoxStyle.Critical, "Can not calculate");
					mdlSupport.MarkAndFocus(mweight_txt);
				}
				else if ((result2 <= 1.0) & (Strings.Len(press_txt.Text) != 0))
				{
					Interaction.MsgBox("Can not calculate vapor density.\r\nPressure mus be > 1", MsgBoxStyle.Critical, "Can not calculate");
					mdlSupport.MarkAndFocus(press_txt);
				}
				else if ((result3 <= 0.0) & (Strings.Len(temp_txt.Text) != 0))
				{
					Interaction.MsgBox("Can not calculate vapor density.\r\nTemperature must be > 0", MsgBoxStyle.Critical, "Can not calculate");
					mdlSupport.MarkAndFocus(temp_txt);
				}
				else if ((result4 <= 0.0) | ((result4 >= 1.1) & (Strings.Len(comp_txt.Text) != 0)))
				{
					Interaction.MsgBox("Can not calculate vapor density.\r\nCompression factor must be between 0 and 1.1", MsgBoxStyle.Critical, "Can not calculate");
					mdlSupport.MarkAndFocus(comp_txt);
				}
				else
				{
					DENS = FNVAPDENS(result, result2, result3, result4);
					rhoG_txt.Text = Strings.Format(DENS / num, "#0.0###");
				}
			}
			finally
			{
				Application.DoEvents();
				_0024STATIC_0024calc_vap_dens_00242001_0024inFunction = false;
			}
		}

		private void set_dens_units()
		{
			if (mUnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
			{
				mweight_unit.Text = "(lb/lbmole)";
				press_unit.Text = "(mmHg)";
				temp_unit.Text = "(°F)";
				dens_unit.Text = "(lb/ft" + Conversions.ToString(Strings.Chr(179)) + ")";
			}
			else
			{
				mweight_unit.Text = "(kg/kmol)";
				press_unit.Text = "(mbar)";
				temp_unit.Text = "(°C)";
				dens_unit.Text = "(kg/m" + Conversions.ToString(Strings.Chr(179)) + ")";
			}
		}

		private void ConvertValuesToNewUnit()
		{
			if (!ValidateInput())
			{
				return;
			}
			if (mdlSupport.IsReallyNumeric(press_txt.Text))
			{
				if (mUnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
				{
					press_txt.Text = Conversions.ToString(Conversions.ToDouble(press_txt.Text) * 3.0 / 4.0);
				}
				else
				{
					press_txt.Text = Conversions.ToString(Conversions.ToDouble(press_txt.Text) * 4.0 / 3.0);
				}
			}
			else
			{
				press_txt.Text = string.Empty;
			}
			if (mdlSupport.IsReallyNumeric(temp_txt.Text))
			{
				if (mUnitTypeModel.unitType == mdlSulcolGlobals.UnitType.US)
				{
					temp_txt.Text = Conversions.ToString(1.8 * Conversions.ToDouble(temp_txt.Text) + 32.0);
				}
				else
				{
					temp_txt.Text = Conversions.ToString(5.0 / 9.0 * (Conversions.ToDouble(temp_txt.Text) - 32.0));
				}
			}
			else
			{
				temp_txt.Text = string.Empty;
			}
		}

		private void cmdAccept_Click(object eventSender, EventArgs eventArgs)
		{
			double result = 0.0;
			double.TryParse(rhoG_txt.Text, out result);
			if (result < double.Epsilon)
			{
				Interaction.MsgBox("Density is 0, thats not valid!");
				return;
			}
			if (mResultTextBox != null)
			{
				mResultTextBox.Focus();
				mResultTextBox.Text = rhoG_txt.Text;
				mResultTextBox.Invalidate();
				mResultTextBox = null;
			}
			Hide();
		}

		private void cmdCancel_Click(object eventSender, EventArgs eventArgs)
		{
			mResultTextBox = null;
			Hide();
		}

		private void comp_txt_Enter(object eventSender, EventArgs eventArgs)
		{
			mdlSupport.MarkAndFocus((Control)eventSender, aFocus: false);
		}

		private void mUnitTypeModel_UnitTypeChanged(mdlSulcolGlobals.UnitType aNewUnitType)
		{
			set_dens_units();
			ConvertValuesToNewUnit();
			calc_vap_dens();
		}

		private void mweight_txt_KeyDown(object eventSender, KeyEventArgs eventArgs)
		{
			checked
			{
				short aKeyCode = (short)eventArgs.KeyCode;
				short shift = (short)unchecked((int)eventArgs.KeyData / 65536);
				HandleKeyDownEvent(aKeyCode, shift);
			}
		}

		private void mweight_txt_Leave(object eventSender, EventArgs eventArgs)
		{
			if (ValidateInput())
			{
				calc_vap_dens();
			}
		}

		private void press_txt_KeyDown(object eventSender, KeyEventArgs eventArgs)
		{
			checked
			{
				short aKeyCode = (short)eventArgs.KeyCode;
				short shift = (short)unchecked((int)eventArgs.KeyData / 65536);
				HandleKeyDownEvent(aKeyCode, shift);
			}
		}

		private void press_txt_Leave(object eventSender, EventArgs eventArgs)
		{
			if (ValidateInput())
			{
				calc_vap_dens();
			}
		}

		private void temp_txt_KeyDown(object eventSender, KeyEventArgs eventArgs)
		{
			checked
			{
				short aKeyCode = (short)eventArgs.KeyCode;
				short shift = (short)unchecked((int)eventArgs.KeyData / 65536);
				HandleKeyDownEvent(aKeyCode, shift);
			}
		}

		private void temp_txt_Leave(object eventSender, EventArgs eventArgs)
		{
			if (ValidateInput())
			{
				calc_vap_dens();
			}
		}

		private void comp_txt_KeyDown(object eventSender, KeyEventArgs eventArgs)
		{
			checked
			{
				short aKeyCode = (short)eventArgs.KeyCode;
				short shift = (short)unchecked((int)eventArgs.KeyData / 65536);
				HandleKeyDownEvent(aKeyCode, shift);
			}
		}

		private void comp_txt_Leave(object eventSender, EventArgs eventArgs)
		{
			if (ValidateInput())
			{
				calc_vap_dens();
			}
		}

		private void HandleKeyDownEvent(short aKeyCode, short Shift)
		{
			if (Shift == 0 && aKeyCode == 13 && ValidateInput())
			{
				calc_vap_dens();
				SendKeys.Send("{TAB}");
			}
		}

		private void frmCalculateVaporDensity_FormClosing(object eventSender, FormClosingEventArgs eventArgs)
		{
			bool cancel = eventArgs.Cancel;
			CloseReason closeReason = eventArgs.CloseReason;
			if (eventArgs.CloseReason == CloseReason.MdiFormClosing)
			{
				eventArgs.Cancel = true;
				return;
			}
			mUnitTypeModel.UnitTypeChanged -= mUnitTypeModel_UnitTypeChanged;
			mUnitTypeModel = null;
			mResultTextBox = null;
			eventArgs.Cancel = cancel;
		}

		public frmCalculateVaporDensity()
		{
			base.FormClosing += frmCalculateVaporDensity_FormClosing;
			InitializeComponent();
			MdiParent = FormAccess.FormMain();
			mUnitTypeModel = mdlSulcolGlobals.UnitTypeModel;
			mUnitTypeModel.UnitTypeChanged += mUnitTypeModel_UnitTypeChanged;
			set_dens_units();
			HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
		}
	}
}
