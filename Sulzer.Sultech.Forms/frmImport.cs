using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility.VB6;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Controls;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	internal class frmImport : Form
	{
		public enum eImportFormat
		{
			ifAspen,
			ifPro2
		}

		private IContainer components;

		[AccessedThroughProperty("run1")]
		private System.Windows.Forms.Button _run1;

		[AccessedThroughProperty("quit")]
		private System.Windows.Forms.Button _quit;

		[AccessedThroughProperty("open1")]
		private System.Windows.Forms.Button _open1;

		[AccessedThroughProperty("Column")]
		private ComboBox _Column;

		[AccessedThroughProperty("Bezeichnung17")]
		private System.Windows.Forms.Label _Bezeichnung17;

		[AccessedThroughProperty("Bezeichnung18")]
		private System.Windows.Forms.Label _Bezeichnung18;

		[AccessedThroughProperty("totts")]
		private System.Windows.Forms.Label _totts;

		[AccessedThroughProperty("Frame2")]
		private System.Windows.Forms.GroupBox _Frame2;

		[AccessedThroughProperty("Clear")]
		private System.Windows.Forms.Button _Clear;

		[AccessedThroughProperty("_stufe_1")]
		private System.Windows.Forms.TextBox __stufe_1;

		[AccessedThroughProperty("_stufe_2")]
		private System.Windows.Forms.TextBox __stufe_2;

		[AccessedThroughProperty("_stufe_3")]
		private System.Windows.Forms.TextBox __stufe_3;

		[AccessedThroughProperty("_stufe_4")]
		private System.Windows.Forms.TextBox __stufe_4;

		[AccessedThroughProperty("_stufe_5")]
		private System.Windows.Forms.TextBox __stufe_5;

		[AccessedThroughProperty("_stufe_6")]
		private System.Windows.Forms.TextBox __stufe_6;

		[AccessedThroughProperty("_stufe_7")]
		private System.Windows.Forms.TextBox __stufe_7;

		[AccessedThroughProperty("_stufe_8")]
		private System.Windows.Forms.TextBox __stufe_8;

		[AccessedThroughProperty("_stufe_9")]
		private System.Windows.Forms.TextBox __stufe_9;

		[AccessedThroughProperty("_stufe_10")]
		private System.Windows.Forms.TextBox __stufe_10;

		[AccessedThroughProperty("_stufe_11")]
		private System.Windows.Forms.TextBox __stufe_11;

		[AccessedThroughProperty("_stufe_12")]
		private System.Windows.Forms.TextBox __stufe_12;

		[AccessedThroughProperty("_stufe_13")]
		private System.Windows.Forms.TextBox __stufe_13;

		[AccessedThroughProperty("_stufe_14")]
		private System.Windows.Forms.TextBox __stufe_14;

		[AccessedThroughProperty("_stufe_15")]
		private System.Windows.Forms.TextBox __stufe_15;

		[AccessedThroughProperty("_stufe_16")]
		private System.Windows.Forms.TextBox __stufe_16;

		[AccessedThroughProperty("Label1")]
		private System.Windows.Forms.Label _Label1;

		[AccessedThroughProperty("Bezeichnung2")]
		private System.Windows.Forms.Label _Bezeichnung2;

		[AccessedThroughProperty("Bezeichnung3")]
		private System.Windows.Forms.Label _Bezeichnung3;

		[AccessedThroughProperty("Bezeichnung4")]
		private System.Windows.Forms.Label _Bezeichnung4;

		[AccessedThroughProperty("Bezeichnung5")]
		private System.Windows.Forms.Label _Bezeichnung5;

		[AccessedThroughProperty("Bezeichnung6")]
		private System.Windows.Forms.Label _Bezeichnung6;

		[AccessedThroughProperty("Bezeichnung7")]
		private System.Windows.Forms.Label _Bezeichnung7;

		[AccessedThroughProperty("Bezeichnung8")]
		private System.Windows.Forms.Label _Bezeichnung8;

		[AccessedThroughProperty("Bezeichnung9")]
		private System.Windows.Forms.Label _Bezeichnung9;

		[AccessedThroughProperty("Bezeichnung10")]
		private System.Windows.Forms.Label _Bezeichnung10;

		[AccessedThroughProperty("Bezeichnung11")]
		private System.Windows.Forms.Label _Bezeichnung11;

		[AccessedThroughProperty("Bezeichnung12")]
		private System.Windows.Forms.Label _Bezeichnung12;

		[AccessedThroughProperty("Bezeichnung13")]
		private System.Windows.Forms.Label _Bezeichnung13;

		[AccessedThroughProperty("Bezeichnung14")]
		private System.Windows.Forms.Label _Bezeichnung14;

		[AccessedThroughProperty("Bezeichnung15")]
		private System.Windows.Forms.Label _Bezeichnung15;

		[AccessedThroughProperty("Bezeichnung16")]
		private System.Windows.Forms.Label _Bezeichnung16;

		[AccessedThroughProperty("Bezeichnung1")]
		private System.Windows.Forms.Label _Bezeichnung1;

		[AccessedThroughProperty("Frame1")]
		private System.Windows.Forms.GroupBox _Frame1;

		[AccessedThroughProperty("stufe")]
		private TextBoxArray _stufe;

		[AccessedThroughProperty("Grid1")]
		private GridViewAsFPSpread _Grid1;

		[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

		[AccessedThroughProperty("DataGridViewTextBoxColumn2")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn2;

		[AccessedThroughProperty("DataGridViewTextBoxColumn3")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn3;

		[AccessedThroughProperty("DataGridViewTextBoxColumn4")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn4;

		[AccessedThroughProperty("DataGridViewTextBoxColumn5")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn5;

		[AccessedThroughProperty("DataGridViewTextBoxColumn6")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn6;

		[AccessedThroughProperty("DataGridViewTextBoxColumn7")]
		private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn7;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		private eImportFormat mImportFormat;

		private const int maxNrTrays = 300;

		private double[] lft;

		private double[] dens_lft;

		private double[] dens_vtt;

		private double[] vis_lft;

		private double[] vis_vtt;

		private double[] surf_lft;

		private string[] vtt;

		private string[] vft;

		private string ref_unit;

		private bool faktor1;

		private bool faktor2;

		private string text_unit;

		private bool faktor3;

		private bool faktor4;

		private bool faktor5;

		private bool faktor6;

		private string Kolonne;

		private short Stages;

		private bool PRO2_version;

		private CFluidData[] fluidDatas;

		private CPackingGeometry[] geometryData;

		private CSectionInternals[] Internals;

		private CMaterialProvider.eMaterialMode materialMode;

		private string mFileToOpen;

		private bool mInitializing;

		public virtual System.Windows.Forms.Button run1
		{
			get
			{
				return _run1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = Run1_Click;
				if (_run1 != null)
				{
					_run1.Click -= value2;
				}
				_run1 = value;
				if (_run1 != null)
				{
					_run1.Click += value2;
				}
			}
		}

		public virtual System.Windows.Forms.Button quit
		{
			get
			{
				return _quit;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = quit_Click;
				if (_quit != null)
				{
					_quit.Click -= value2;
				}
				_quit = value;
				if (_quit != null)
				{
					_quit.Click += value2;
				}
			}
		}

		public virtual System.Windows.Forms.Button open1
		{
			get
			{
				return _open1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = Open1_Click;
				if (_open1 != null)
				{
					_open1.Click -= value2;
				}
				_open1 = value;
				if (_open1 != null)
				{
					_open1.Click += value2;
				}
			}
		}

		public virtual ComboBox Column
		{
			get
			{
				return _Column;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = Column_SelectedIndexChanged;
				if (_Column != null)
				{
					_Column.SelectedIndexChanged -= value2;
				}
				_Column = value;
				if (_Column != null)
				{
					_Column.SelectedIndexChanged += value2;
				}
			}
		}

		public virtual System.Windows.Forms.Label Bezeichnung17
		{
			get
			{
				return _Bezeichnung17;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Bezeichnung17 = value;
			}
		}

		public virtual System.Windows.Forms.Label Bezeichnung18
		{
			get
			{
				return _Bezeichnung18;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Bezeichnung18 = value;
			}
		}

		public virtual System.Windows.Forms.Label totts
		{
			get
			{
				return _totts;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_totts = value;
			}
		}

		public virtual System.Windows.Forms.GroupBox Frame2
		{
			get
			{
				return _Frame2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Frame2 = value;
			}
		}

		public virtual System.Windows.Forms.Button Clear
		{
			get
			{
				return _Clear;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = Clear_Click;
				if (_Clear != null)
				{
					_Clear.Click -= value2;
				}
				_Clear = value;
				if (_Clear != null)
				{
					_Clear.Click += value2;
				}
			}
		}

		public virtual System.Windows.Forms.TextBox _stufe_1
		{
			get
			{
				return __stufe_1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				__stufe_1 = value;
			}
		}

		public virtual System.Windows.Forms.TextBox _stufe_2
		{
			get
			{
				return __stufe_2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				__stufe_2 = value;
			}
		}

		public virtual System.Windows.Forms.TextBox _stufe_3
		{
			get
			{
				return __stufe_3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				__stufe_3 = value;
			}
		}

		public virtual System.Windows.Forms.TextBox _stufe_4
		{
			get
			{
				return __stufe_4;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				__stufe_4 = value;
			}
		}

		public virtual System.Windows.Forms.TextBox _stufe_5
		{
			get
			{
				return __stufe_5;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				__stufe_5 = value;
			}
		}

		public virtual System.Windows.Forms.TextBox _stufe_6
		{
			get
			{
				return __stufe_6;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				__stufe_6 = value;
			}
		}

		public virtual System.Windows.Forms.TextBox _stufe_7
		{
			get
			{
				return __stufe_7;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				__stufe_7 = value;
			}
		}

		public virtual System.Windows.Forms.TextBox _stufe_8
		{
			get
			{
				return __stufe_8;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				__stufe_8 = value;
			}
		}

		public virtual System.Windows.Forms.TextBox _stufe_9
		{
			get
			{
				return __stufe_9;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				__stufe_9 = value;
			}
		}

		public virtual System.Windows.Forms.TextBox _stufe_10
		{
			get
			{
				return __stufe_10;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				__stufe_10 = value;
			}
		}

		public virtual System.Windows.Forms.TextBox _stufe_11
		{
			get
			{
				return __stufe_11;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				__stufe_11 = value;
			}
		}

		public virtual System.Windows.Forms.TextBox _stufe_12
		{
			get
			{
				return __stufe_12;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				__stufe_12 = value;
			}
		}

		public virtual System.Windows.Forms.TextBox _stufe_13
		{
			get
			{
				return __stufe_13;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				__stufe_13 = value;
			}
		}

		public virtual System.Windows.Forms.TextBox _stufe_14
		{
			get
			{
				return __stufe_14;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				__stufe_14 = value;
			}
		}

		public virtual System.Windows.Forms.TextBox _stufe_15
		{
			get
			{
				return __stufe_15;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				__stufe_15 = value;
			}
		}

		public virtual System.Windows.Forms.TextBox _stufe_16
		{
			get
			{
				return __stufe_16;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				__stufe_16 = value;
			}
		}

		public virtual System.Windows.Forms.Label Label1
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

		public virtual System.Windows.Forms.Label Bezeichnung2
		{
			get
			{
				return _Bezeichnung2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Bezeichnung2 = value;
			}
		}

		public virtual System.Windows.Forms.Label Bezeichnung3
		{
			get
			{
				return _Bezeichnung3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Bezeichnung3 = value;
			}
		}

		public virtual System.Windows.Forms.Label Bezeichnung4
		{
			get
			{
				return _Bezeichnung4;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Bezeichnung4 = value;
			}
		}

		public virtual System.Windows.Forms.Label Bezeichnung5
		{
			get
			{
				return _Bezeichnung5;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Bezeichnung5 = value;
			}
		}

		public virtual System.Windows.Forms.Label Bezeichnung6
		{
			get
			{
				return _Bezeichnung6;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Bezeichnung6 = value;
			}
		}

		public virtual System.Windows.Forms.Label Bezeichnung7
		{
			get
			{
				return _Bezeichnung7;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Bezeichnung7 = value;
			}
		}

		public virtual System.Windows.Forms.Label Bezeichnung8
		{
			get
			{
				return _Bezeichnung8;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Bezeichnung8 = value;
			}
		}

		public virtual System.Windows.Forms.Label Bezeichnung9
		{
			get
			{
				return _Bezeichnung9;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Bezeichnung9 = value;
			}
		}

		public virtual System.Windows.Forms.Label Bezeichnung10
		{
			get
			{
				return _Bezeichnung10;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Bezeichnung10 = value;
			}
		}

		public virtual System.Windows.Forms.Label Bezeichnung11
		{
			get
			{
				return _Bezeichnung11;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Bezeichnung11 = value;
			}
		}

		public virtual System.Windows.Forms.Label Bezeichnung12
		{
			get
			{
				return _Bezeichnung12;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Bezeichnung12 = value;
			}
		}

		public virtual System.Windows.Forms.Label Bezeichnung13
		{
			get
			{
				return _Bezeichnung13;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Bezeichnung13 = value;
			}
		}

		public virtual System.Windows.Forms.Label Bezeichnung14
		{
			get
			{
				return _Bezeichnung14;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Bezeichnung14 = value;
			}
		}

		public virtual System.Windows.Forms.Label Bezeichnung15
		{
			get
			{
				return _Bezeichnung15;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Bezeichnung15 = value;
			}
		}

		public virtual System.Windows.Forms.Label Bezeichnung16
		{
			get
			{
				return _Bezeichnung16;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Bezeichnung16 = value;
			}
		}

		public virtual System.Windows.Forms.Label Bezeichnung1
		{
			get
			{
				return _Bezeichnung1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Bezeichnung1 = value;
			}
		}

		public virtual System.Windows.Forms.GroupBox Frame1
		{
			get
			{
				return _Frame1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Frame1 = value;
			}
		}

		public virtual TextBoxArray stufe
		{
			get
			{
				return _stufe;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyEventHandler obj = stufe_KeyDown;
				if (_stufe != null)
				{
					_stufe.KeyDown -= obj;
				}
				_stufe = value;
				if (_stufe != null)
				{
					_stufe.KeyDown += obj;
				}
			}
		}

		internal virtual GridViewAsFPSpread Grid1
		{
			get
			{
				return _Grid1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Grid1 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn1
		{
			get
			{
				return _DataGridViewTextBoxColumn1;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_DataGridViewTextBoxColumn1 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn2
		{
			get
			{
				return _DataGridViewTextBoxColumn2;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_DataGridViewTextBoxColumn2 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn3
		{
			get
			{
				return _DataGridViewTextBoxColumn3;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_DataGridViewTextBoxColumn3 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn4
		{
			get
			{
				return _DataGridViewTextBoxColumn4;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_DataGridViewTextBoxColumn4 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn5
		{
			get
			{
				return _DataGridViewTextBoxColumn5;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_DataGridViewTextBoxColumn5 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn6
		{
			get
			{
				return _DataGridViewTextBoxColumn6;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_DataGridViewTextBoxColumn6 = value;
			}
		}

		internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn7
		{
			get
			{
				return _DataGridViewTextBoxColumn7;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_DataGridViewTextBoxColumn7 = value;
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
			this.components = new System.ComponentModel.Container();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			this.Frame2 = new System.Windows.Forms.GroupBox();
			this.run1 = new System.Windows.Forms.Button();
			this.quit = new System.Windows.Forms.Button();
			this.open1 = new System.Windows.Forms.Button();
			this.Column = new System.Windows.Forms.ComboBox();
			this.Bezeichnung17 = new System.Windows.Forms.Label();
			this.Bezeichnung18 = new System.Windows.Forms.Label();
			this.totts = new System.Windows.Forms.Label();
			this.Frame1 = new System.Windows.Forms.GroupBox();
			this.Grid1 = new Sulzer.Sultech.Controls.GridViewAsFPSpread();
			this.DataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Clear = new System.Windows.Forms.Button();
			this._stufe_1 = new System.Windows.Forms.TextBox();
			this._stufe_2 = new System.Windows.Forms.TextBox();
			this._stufe_3 = new System.Windows.Forms.TextBox();
			this._stufe_4 = new System.Windows.Forms.TextBox();
			this._stufe_5 = new System.Windows.Forms.TextBox();
			this._stufe_6 = new System.Windows.Forms.TextBox();
			this._stufe_7 = new System.Windows.Forms.TextBox();
			this._stufe_8 = new System.Windows.Forms.TextBox();
			this._stufe_9 = new System.Windows.Forms.TextBox();
			this._stufe_10 = new System.Windows.Forms.TextBox();
			this._stufe_11 = new System.Windows.Forms.TextBox();
			this._stufe_12 = new System.Windows.Forms.TextBox();
			this._stufe_13 = new System.Windows.Forms.TextBox();
			this._stufe_14 = new System.Windows.Forms.TextBox();
			this._stufe_15 = new System.Windows.Forms.TextBox();
			this._stufe_16 = new System.Windows.Forms.TextBox();
			this.Label1 = new System.Windows.Forms.Label();
			this.Bezeichnung2 = new System.Windows.Forms.Label();
			this.Bezeichnung3 = new System.Windows.Forms.Label();
			this.Bezeichnung4 = new System.Windows.Forms.Label();
			this.Bezeichnung5 = new System.Windows.Forms.Label();
			this.Bezeichnung6 = new System.Windows.Forms.Label();
			this.Bezeichnung7 = new System.Windows.Forms.Label();
			this.Bezeichnung8 = new System.Windows.Forms.Label();
			this.Bezeichnung9 = new System.Windows.Forms.Label();
			this.Bezeichnung10 = new System.Windows.Forms.Label();
			this.Bezeichnung11 = new System.Windows.Forms.Label();
			this.Bezeichnung12 = new System.Windows.Forms.Label();
			this.Bezeichnung13 = new System.Windows.Forms.Label();
			this.Bezeichnung14 = new System.Windows.Forms.Label();
			this.Bezeichnung15 = new System.Windows.Forms.Label();
			this.Bezeichnung16 = new System.Windows.Forms.Label();
			this.Bezeichnung1 = new System.Windows.Forms.Label();
			this.stufe = new Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray(this.components);
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			this.Frame2.SuspendLayout();
			this.Frame1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.Grid1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.stufe).BeginInit();
			this.SuspendLayout();
			this.Frame2.BackColor = System.Drawing.SystemColors.Control;
			this.Frame2.Controls.Add(this.run1);
			this.Frame2.Controls.Add(this.quit);
			this.Frame2.Controls.Add(this.open1);
			this.Frame2.Controls.Add(this.Column);
			this.Frame2.Controls.Add(this.Bezeichnung17);
			this.Frame2.Controls.Add(this.Bezeichnung18);
			this.Frame2.Controls.Add(this.totts);
			this.Frame2.Dock = System.Windows.Forms.DockStyle.Top;
			this.Frame2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.Frame2.ForeColor = System.Drawing.SystemColors.ControlText;
			System.Drawing.Point point2 = (this.Frame2.Location = new System.Drawing.Point(0, 0));
			this.Frame2.Name = "Frame2";
			System.Windows.Forms.Padding padding2 = (this.Frame2.Padding = new System.Windows.Forms.Padding(0));
			this.Frame2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.Frame2.Size = new System.Drawing.Size(644, 93));
			this.Frame2.TabIndex = 34;
			this.Frame2.TabStop = false;
			this.run1.BackColor = System.Drawing.SystemColors.Control;
			this.run1.Cursor = System.Windows.Forms.Cursors.Default;
			this.run1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.run1.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.run1.Location = new System.Drawing.Point(160, 20));
			this.run1.Name = "run1";
			this.run1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.run1.Size = new System.Drawing.Size(134, 25));
			this.run1.TabIndex = 42;
			this.run1.Text = "&Run";
			this.run1.UseVisualStyleBackColor = false;
			this.quit.BackColor = System.Drawing.SystemColors.Control;
			this.quit.Cursor = System.Windows.Forms.Cursors.Default;
			this.quit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.quit.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.quit.Location = new System.Drawing.Point(304, 20));
			this.quit.Name = "quit";
			this.quit.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.quit.Size = new System.Drawing.Size(134, 25));
			this.quit.TabIndex = 41;
			this.quit.Text = "Back to &SULCOL";
			this.quit.UseVisualStyleBackColor = false;
			this.open1.BackColor = System.Drawing.SystemColors.Control;
			this.open1.Cursor = System.Windows.Forms.Cursors.Default;
			this.open1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.open1.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.open1.Location = new System.Drawing.Point(16, 20));
			this.open1.Name = "open1";
			this.open1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.open1.Size = new System.Drawing.Size(134, 25));
			this.open1.TabIndex = 38;
			this.open1.Text = "&Open file";
			this.open1.UseVisualStyleBackColor = false;
			this.Column.BackColor = System.Drawing.Color.White;
			this.Column.Cursor = System.Windows.Forms.Cursors.Default;
			this.Column.ForeColor = System.Drawing.Color.Black;
			point2 = (this.Column.Location = new System.Drawing.Point(79, 60));
			this.Column.Name = "Column";
			this.Column.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Column.Size = new System.Drawing.Size(360, 21));
			this.Column.TabIndex = 0;
			this.Column.Visible = false;
			this.Bezeichnung17.BackColor = System.Drawing.SystemColors.Control;
			this.Bezeichnung17.Cursor = System.Windows.Forms.Cursors.Default;
			this.Bezeichnung17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.Bezeichnung17.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Bezeichnung17.Location = new System.Drawing.Point(11, 62));
			this.Bezeichnung17.Name = "Bezeichnung17";
			this.Bezeichnung17.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Bezeichnung17.Size = new System.Drawing.Size(51, 17));
			this.Bezeichnung17.TabIndex = 37;
			this.Bezeichnung17.Text = "Column :";
			this.Bezeichnung18.BackColor = System.Drawing.SystemColors.Control;
			this.Bezeichnung18.Cursor = System.Windows.Forms.Cursors.Default;
			this.Bezeichnung18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.Bezeichnung18.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Bezeichnung18.Location = new System.Drawing.Point(450, 65));
			this.Bezeichnung18.Name = "Bezeichnung18";
			this.Bezeichnung18.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Bezeichnung18.Size = new System.Drawing.Size(89, 17));
			this.Bezeichnung18.TabIndex = 36;
			this.Bezeichnung18.Text = "Number of TS: ";
			this.totts.BackColor = System.Drawing.SystemColors.Control;
			this.totts.Cursor = System.Windows.Forms.Cursors.Default;
			this.totts.ForeColor = System.Drawing.Color.Black;
			point2 = (this.totts.Location = new System.Drawing.Point(550, 63));
			this.totts.Name = "totts";
			this.totts.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.totts.Size = new System.Drawing.Size(61, 17));
			this.totts.TabIndex = 35;
			this.Frame1.BackColor = System.Drawing.SystemColors.Control;
			this.Frame1.Controls.Add(this.Grid1);
			this.Frame1.Controls.Add(this.Clear);
			this.Frame1.Controls.Add(this._stufe_1);
			this.Frame1.Controls.Add(this._stufe_2);
			this.Frame1.Controls.Add(this._stufe_3);
			this.Frame1.Controls.Add(this._stufe_4);
			this.Frame1.Controls.Add(this._stufe_5);
			this.Frame1.Controls.Add(this._stufe_6);
			this.Frame1.Controls.Add(this._stufe_7);
			this.Frame1.Controls.Add(this._stufe_8);
			this.Frame1.Controls.Add(this._stufe_9);
			this.Frame1.Controls.Add(this._stufe_10);
			this.Frame1.Controls.Add(this._stufe_11);
			this.Frame1.Controls.Add(this._stufe_12);
			this.Frame1.Controls.Add(this._stufe_13);
			this.Frame1.Controls.Add(this._stufe_14);
			this.Frame1.Controls.Add(this._stufe_15);
			this.Frame1.Controls.Add(this._stufe_16);
			this.Frame1.Controls.Add(this.Label1);
			this.Frame1.Controls.Add(this.Bezeichnung2);
			this.Frame1.Controls.Add(this.Bezeichnung3);
			this.Frame1.Controls.Add(this.Bezeichnung4);
			this.Frame1.Controls.Add(this.Bezeichnung5);
			this.Frame1.Controls.Add(this.Bezeichnung6);
			this.Frame1.Controls.Add(this.Bezeichnung7);
			this.Frame1.Controls.Add(this.Bezeichnung8);
			this.Frame1.Controls.Add(this.Bezeichnung9);
			this.Frame1.Controls.Add(this.Bezeichnung10);
			this.Frame1.Controls.Add(this.Bezeichnung11);
			this.Frame1.Controls.Add(this.Bezeichnung12);
			this.Frame1.Controls.Add(this.Bezeichnung13);
			this.Frame1.Controls.Add(this.Bezeichnung14);
			this.Frame1.Controls.Add(this.Bezeichnung15);
			this.Frame1.Controls.Add(this.Bezeichnung16);
			this.Frame1.Controls.Add(this.Bezeichnung1);
			this.Frame1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.Frame1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.Frame1.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Frame1.Location = new System.Drawing.Point(0, 93));
			this.Frame1.Name = "Frame1";
			padding2 = (this.Frame1.Padding = new System.Windows.Forms.Padding(0));
			this.Frame1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Frame1.Size = new System.Drawing.Size(644, 430));
			this.Frame1.TabIndex = 1;
			this.Frame1.TabStop = false;
			this.Grid1.AllowUserToAddRows = false;
			this.Grid1.AllowUserToDeleteRows = false;
			this.Grid1.AllowUserToResizeColumns = false;
			this.Grid1.AllowUserToResizeRows = false;
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.Grid1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.Grid1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.Grid1.Columns.AddRange(this.DataGridViewTextBoxColumn1, this.DataGridViewTextBoxColumn2, this.DataGridViewTextBoxColumn3, this.DataGridViewTextBoxColumn4, this.DataGridViewTextBoxColumn5, this.DataGridViewTextBoxColumn6, this.DataGridViewTextBoxColumn7);
			point2 = (this.Grid1.Location = new System.Drawing.Point(136, 48));
			this.Grid1.Name = "Grid1";
			this.Grid1.ReadOnly = true;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.Grid1.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.Grid1.RowHeadersVisible = false;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.Grid1.RowsDefaultCellStyle = dataGridViewCellStyle3;
			this.Grid1.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
			this.Grid1.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.Grid1.RowTemplate.Height = 18;
			size2 = (this.Grid1.Size = new System.Drawing.Size(450, 314));
			this.Grid1.TabIndex = 44;
			this.Grid1.WrapperCellBackColor = System.Drawing.Color.Empty;
			this.Grid1.WrapperCellForeColor = System.Drawing.Color.Empty;
			this.Grid1.WrapperCol = 1;
			this.Grid1.WrapperMaxCols = 7;
			this.Grid1.WrapperMaxRows = 16;
			this.Grid1.WrapperRow = 1;
			this.Grid1.WrapperRowHidden = false;
			this.Grid1.WrapperValue = null;
			this.DataGridViewTextBoxColumn1.HeaderText = " A";
			this.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
			this.DataGridViewTextBoxColumn1.ReadOnly = true;
			this.DataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.DataGridViewTextBoxColumn1.Width = 63;
			this.DataGridViewTextBoxColumn2.HeaderText = " B";
			this.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2";
			this.DataGridViewTextBoxColumn2.ReadOnly = true;
			this.DataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.DataGridViewTextBoxColumn2.Width = 63;
			this.DataGridViewTextBoxColumn3.HeaderText = " C";
			this.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3";
			this.DataGridViewTextBoxColumn3.ReadOnly = true;
			this.DataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.DataGridViewTextBoxColumn3.Width = 63;
			this.DataGridViewTextBoxColumn4.HeaderText = " D";
			this.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4";
			this.DataGridViewTextBoxColumn4.ReadOnly = true;
			this.DataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.DataGridViewTextBoxColumn4.Width = 63;
			this.DataGridViewTextBoxColumn5.HeaderText = " E";
			this.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5";
			this.DataGridViewTextBoxColumn5.ReadOnly = true;
			this.DataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.DataGridViewTextBoxColumn5.Width = 63;
			this.DataGridViewTextBoxColumn6.HeaderText = " F";
			this.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6";
			this.DataGridViewTextBoxColumn6.ReadOnly = true;
			this.DataGridViewTextBoxColumn6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.DataGridViewTextBoxColumn6.Width = 63;
			this.DataGridViewTextBoxColumn7.HeaderText = " G";
			this.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7";
			this.DataGridViewTextBoxColumn7.ReadOnly = true;
			this.DataGridViewTextBoxColumn7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this.DataGridViewTextBoxColumn7.Width = 63;
			this.Clear.BackColor = System.Drawing.SystemColors.Control;
			this.Clear.Cursor = System.Windows.Forms.Cursors.Default;
			this.Clear.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.Clear.Location = new System.Drawing.Point(70, 372));
			this.Clear.Name = "Clear";
			this.Clear.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Clear.Size = new System.Drawing.Size(52, 22));
			this.Clear.TabIndex = 40;
			this.Clear.Text = "Clear ^";
			this.Clear.UseVisualStyleBackColor = false;
			this._stufe_1.AcceptsReturn = true;
			this._stufe_1.BackColor = System.Drawing.SystemColors.Window;
			this._stufe_1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this._stufe_1.Cursor = System.Windows.Forms.Cursors.IBeam;
			this._stufe_1.ForeColor = System.Drawing.SystemColors.WindowText;
			this._stufe_1.HideSelection = false;
			this.stufe.SetIndex(this._stufe_1, 1);
			point2 = (this._stufe_1.Location = new System.Drawing.Point(80, 68));
			this._stufe_1.MaxLength = 0;
			this._stufe_1.Name = "_stufe_1";
			this._stufe_1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this._stufe_1.Size = new System.Drawing.Size(37, 20));
			this._stufe_1.TabIndex = 2;
			this._stufe_2.AcceptsReturn = true;
			this._stufe_2.BackColor = System.Drawing.SystemColors.Window;
			this._stufe_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this._stufe_2.Cursor = System.Windows.Forms.Cursors.IBeam;
			this._stufe_2.ForeColor = System.Drawing.SystemColors.WindowText;
			this.stufe.SetIndex(this._stufe_2, 2);
			point2 = (this._stufe_2.Location = new System.Drawing.Point(80, 86));
			this._stufe_2.MaxLength = 0;
			this._stufe_2.Name = "_stufe_2";
			this._stufe_2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this._stufe_2.Size = new System.Drawing.Size(37, 20));
			this._stufe_2.TabIndex = 3;
			this._stufe_3.AcceptsReturn = true;
			this._stufe_3.BackColor = System.Drawing.SystemColors.Window;
			this._stufe_3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this._stufe_3.Cursor = System.Windows.Forms.Cursors.IBeam;
			this._stufe_3.ForeColor = System.Drawing.SystemColors.WindowText;
			this.stufe.SetIndex(this._stufe_3, 3);
			point2 = (this._stufe_3.Location = new System.Drawing.Point(80, 104));
			this._stufe_3.MaxLength = 0;
			this._stufe_3.Name = "_stufe_3";
			this._stufe_3.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this._stufe_3.Size = new System.Drawing.Size(37, 20));
			this._stufe_3.TabIndex = 4;
			this._stufe_4.AcceptsReturn = true;
			this._stufe_4.BackColor = System.Drawing.SystemColors.Window;
			this._stufe_4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this._stufe_4.Cursor = System.Windows.Forms.Cursors.IBeam;
			this._stufe_4.ForeColor = System.Drawing.SystemColors.WindowText;
			this.stufe.SetIndex(this._stufe_4, 4);
			point2 = (this._stufe_4.Location = new System.Drawing.Point(80, 122));
			this._stufe_4.MaxLength = 0;
			this._stufe_4.Name = "_stufe_4";
			this._stufe_4.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this._stufe_4.Size = new System.Drawing.Size(37, 20));
			this._stufe_4.TabIndex = 5;
			this._stufe_5.AcceptsReturn = true;
			this._stufe_5.BackColor = System.Drawing.SystemColors.Window;
			this._stufe_5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this._stufe_5.Cursor = System.Windows.Forms.Cursors.IBeam;
			this._stufe_5.ForeColor = System.Drawing.SystemColors.WindowText;
			this.stufe.SetIndex(this._stufe_5, 5);
			point2 = (this._stufe_5.Location = new System.Drawing.Point(80, 140));
			this._stufe_5.MaxLength = 0;
			this._stufe_5.Name = "_stufe_5";
			this._stufe_5.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this._stufe_5.Size = new System.Drawing.Size(37, 20));
			this._stufe_5.TabIndex = 6;
			this._stufe_6.AcceptsReturn = true;
			this._stufe_6.BackColor = System.Drawing.SystemColors.Window;
			this._stufe_6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this._stufe_6.Cursor = System.Windows.Forms.Cursors.IBeam;
			this._stufe_6.ForeColor = System.Drawing.SystemColors.WindowText;
			this.stufe.SetIndex(this._stufe_6, 6);
			point2 = (this._stufe_6.Location = new System.Drawing.Point(80, 158));
			this._stufe_6.MaxLength = 0;
			this._stufe_6.Name = "_stufe_6";
			this._stufe_6.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this._stufe_6.Size = new System.Drawing.Size(37, 20));
			this._stufe_6.TabIndex = 7;
			this._stufe_7.AcceptsReturn = true;
			this._stufe_7.BackColor = System.Drawing.SystemColors.Window;
			this._stufe_7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this._stufe_7.Cursor = System.Windows.Forms.Cursors.IBeam;
			this._stufe_7.ForeColor = System.Drawing.SystemColors.WindowText;
			this.stufe.SetIndex(this._stufe_7, 7);
			point2 = (this._stufe_7.Location = new System.Drawing.Point(80, 176));
			this._stufe_7.MaxLength = 0;
			this._stufe_7.Name = "_stufe_7";
			this._stufe_7.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this._stufe_7.Size = new System.Drawing.Size(37, 20));
			this._stufe_7.TabIndex = 8;
			this._stufe_8.AcceptsReturn = true;
			this._stufe_8.BackColor = System.Drawing.SystemColors.Window;
			this._stufe_8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this._stufe_8.Cursor = System.Windows.Forms.Cursors.IBeam;
			this._stufe_8.ForeColor = System.Drawing.SystemColors.WindowText;
			this.stufe.SetIndex(this._stufe_8, 8);
			point2 = (this._stufe_8.Location = new System.Drawing.Point(80, 194));
			this._stufe_8.MaxLength = 0;
			this._stufe_8.Name = "_stufe_8";
			this._stufe_8.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this._stufe_8.Size = new System.Drawing.Size(37, 20));
			this._stufe_8.TabIndex = 9;
			this._stufe_9.AcceptsReturn = true;
			this._stufe_9.BackColor = System.Drawing.SystemColors.Window;
			this._stufe_9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this._stufe_9.Cursor = System.Windows.Forms.Cursors.IBeam;
			this._stufe_9.ForeColor = System.Drawing.SystemColors.WindowText;
			this.stufe.SetIndex(this._stufe_9, 9);
			point2 = (this._stufe_9.Location = new System.Drawing.Point(80, 212));
			this._stufe_9.MaxLength = 0;
			this._stufe_9.Name = "_stufe_9";
			this._stufe_9.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this._stufe_9.Size = new System.Drawing.Size(37, 20));
			this._stufe_9.TabIndex = 10;
			this._stufe_10.AcceptsReturn = true;
			this._stufe_10.BackColor = System.Drawing.SystemColors.Window;
			this._stufe_10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this._stufe_10.Cursor = System.Windows.Forms.Cursors.IBeam;
			this._stufe_10.ForeColor = System.Drawing.SystemColors.WindowText;
			this.stufe.SetIndex(this._stufe_10, 10);
			point2 = (this._stufe_10.Location = new System.Drawing.Point(80, 230));
			this._stufe_10.MaxLength = 0;
			this._stufe_10.Name = "_stufe_10";
			this._stufe_10.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this._stufe_10.Size = new System.Drawing.Size(37, 20));
			this._stufe_10.TabIndex = 11;
			this._stufe_11.AcceptsReturn = true;
			this._stufe_11.BackColor = System.Drawing.SystemColors.Window;
			this._stufe_11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this._stufe_11.Cursor = System.Windows.Forms.Cursors.IBeam;
			this._stufe_11.ForeColor = System.Drawing.SystemColors.WindowText;
			this.stufe.SetIndex(this._stufe_11, 11);
			point2 = (this._stufe_11.Location = new System.Drawing.Point(80, 248));
			this._stufe_11.MaxLength = 0;
			this._stufe_11.Name = "_stufe_11";
			this._stufe_11.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this._stufe_11.Size = new System.Drawing.Size(37, 20));
			this._stufe_11.TabIndex = 12;
			this._stufe_12.AcceptsReturn = true;
			this._stufe_12.BackColor = System.Drawing.SystemColors.Window;
			this._stufe_12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this._stufe_12.Cursor = System.Windows.Forms.Cursors.IBeam;
			this._stufe_12.ForeColor = System.Drawing.SystemColors.WindowText;
			this.stufe.SetIndex(this._stufe_12, 12);
			point2 = (this._stufe_12.Location = new System.Drawing.Point(80, 266));
			this._stufe_12.MaxLength = 0;
			this._stufe_12.Name = "_stufe_12";
			this._stufe_12.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this._stufe_12.Size = new System.Drawing.Size(37, 20));
			this._stufe_12.TabIndex = 13;
			this._stufe_13.AcceptsReturn = true;
			this._stufe_13.BackColor = System.Drawing.SystemColors.Window;
			this._stufe_13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this._stufe_13.Cursor = System.Windows.Forms.Cursors.IBeam;
			this._stufe_13.ForeColor = System.Drawing.SystemColors.WindowText;
			this.stufe.SetIndex(this._stufe_13, 13);
			point2 = (this._stufe_13.Location = new System.Drawing.Point(80, 284));
			this._stufe_13.MaxLength = 0;
			this._stufe_13.Name = "_stufe_13";
			this._stufe_13.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this._stufe_13.Size = new System.Drawing.Size(37, 20));
			this._stufe_13.TabIndex = 14;
			this._stufe_14.AcceptsReturn = true;
			this._stufe_14.BackColor = System.Drawing.SystemColors.Window;
			this._stufe_14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this._stufe_14.Cursor = System.Windows.Forms.Cursors.IBeam;
			this._stufe_14.ForeColor = System.Drawing.SystemColors.WindowText;
			this.stufe.SetIndex(this._stufe_14, 14);
			point2 = (this._stufe_14.Location = new System.Drawing.Point(80, 302));
			this._stufe_14.MaxLength = 0;
			this._stufe_14.Name = "_stufe_14";
			this._stufe_14.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this._stufe_14.Size = new System.Drawing.Size(37, 20));
			this._stufe_14.TabIndex = 15;
			this._stufe_15.AcceptsReturn = true;
			this._stufe_15.BackColor = System.Drawing.SystemColors.Window;
			this._stufe_15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this._stufe_15.Cursor = System.Windows.Forms.Cursors.IBeam;
			this._stufe_15.ForeColor = System.Drawing.SystemColors.WindowText;
			this.stufe.SetIndex(this._stufe_15, 15);
			point2 = (this._stufe_15.Location = new System.Drawing.Point(80, 320));
			this._stufe_15.MaxLength = 0;
			this._stufe_15.Name = "_stufe_15";
			this._stufe_15.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this._stufe_15.Size = new System.Drawing.Size(37, 20));
			this._stufe_15.TabIndex = 16;
			this._stufe_16.AcceptsReturn = true;
			this._stufe_16.BackColor = System.Drawing.SystemColors.Window;
			this._stufe_16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this._stufe_16.Cursor = System.Windows.Forms.Cursors.IBeam;
			this._stufe_16.ForeColor = System.Drawing.SystemColors.WindowText;
			this.stufe.SetIndex(this._stufe_16, 16);
			point2 = (this._stufe_16.Location = new System.Drawing.Point(80, 339));
			this._stufe_16.MaxLength = 0;
			this._stufe_16.Name = "_stufe_16";
			this._stufe_16.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this._stufe_16.Size = new System.Drawing.Size(37, 20));
			this._stufe_16.TabIndex = 17;
			this.Label1.AutoSize = true;
			this.Label1.BackColor = System.Drawing.SystemColors.Control;
			this.Label1.Cursor = System.Windows.Forms.Cursors.Default;
			this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.Label1.ForeColor = System.Drawing.Color.Black;
			point2 = (this.Label1.Location = new System.Drawing.Point(470, 19));
			this.Label1.Name = "Label1";
			this.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Label1.Size = new System.Drawing.Size(33, 13));
			this.Label1.TabIndex = 39;
			this.Label1.Text = "VisG";
			this.Bezeichnung2.BackColor = System.Drawing.SystemColors.Control;
			this.Bezeichnung2.Cursor = System.Windows.Forms.Cursors.Default;
			this.Bezeichnung2.ForeColor = System.Drawing.Color.Black;
			point2 = (this.Bezeichnung2.Location = new System.Drawing.Point(17, 79));
			this.Bezeichnung2.Name = "Bezeichnung2";
			this.Bezeichnung2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Bezeichnung2.Size = new System.Drawing.Size(65, 17));
			this.Bezeichnung2.TabIndex = 33;
			this.Bezeichnung2.Text = "Section 1 :";
			this.Bezeichnung3.BackColor = System.Drawing.SystemColors.Control;
			this.Bezeichnung3.Cursor = System.Windows.Forms.Cursors.Default;
			this.Bezeichnung3.ForeColor = System.Drawing.Color.Black;
			point2 = (this.Bezeichnung3.Location = new System.Drawing.Point(17, 117));
			this.Bezeichnung3.Name = "Bezeichnung3";
			this.Bezeichnung3.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Bezeichnung3.Size = new System.Drawing.Size(65, 17));
			this.Bezeichnung3.TabIndex = 32;
			this.Bezeichnung3.Text = "Section 2 :";
			this.Bezeichnung4.BackColor = System.Drawing.SystemColors.Control;
			this.Bezeichnung4.Cursor = System.Windows.Forms.Cursors.Default;
			this.Bezeichnung4.ForeColor = System.Drawing.Color.Black;
			point2 = (this.Bezeichnung4.Location = new System.Drawing.Point(17, 153));
			this.Bezeichnung4.Name = "Bezeichnung4";
			this.Bezeichnung4.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Bezeichnung4.Size = new System.Drawing.Size(65, 17));
			this.Bezeichnung4.TabIndex = 31;
			this.Bezeichnung4.Text = "Section 3 :";
			this.Bezeichnung5.BackColor = System.Drawing.SystemColors.Control;
			this.Bezeichnung5.Cursor = System.Windows.Forms.Cursors.Default;
			this.Bezeichnung5.ForeColor = System.Drawing.Color.Black;
			point2 = (this.Bezeichnung5.Location = new System.Drawing.Point(17, 188));
			this.Bezeichnung5.Name = "Bezeichnung5";
			this.Bezeichnung5.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Bezeichnung5.Size = new System.Drawing.Size(65, 17));
			this.Bezeichnung5.TabIndex = 30;
			this.Bezeichnung5.Text = "Section 4 :";
			this.Bezeichnung6.BackColor = System.Drawing.SystemColors.Control;
			this.Bezeichnung6.Cursor = System.Windows.Forms.Cursors.Default;
			this.Bezeichnung6.ForeColor = System.Drawing.Color.Black;
			point2 = (this.Bezeichnung6.Location = new System.Drawing.Point(17, 224));
			this.Bezeichnung6.Name = "Bezeichnung6";
			this.Bezeichnung6.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Bezeichnung6.Size = new System.Drawing.Size(65, 17));
			this.Bezeichnung6.TabIndex = 29;
			this.Bezeichnung6.Text = "Section 5 :";
			this.Bezeichnung7.BackColor = System.Drawing.SystemColors.Control;
			this.Bezeichnung7.Cursor = System.Windows.Forms.Cursors.Default;
			this.Bezeichnung7.ForeColor = System.Drawing.Color.Black;
			point2 = (this.Bezeichnung7.Location = new System.Drawing.Point(17, 261));
			this.Bezeichnung7.Name = "Bezeichnung7";
			this.Bezeichnung7.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Bezeichnung7.Size = new System.Drawing.Size(65, 17));
			this.Bezeichnung7.TabIndex = 28;
			this.Bezeichnung7.Text = "Section 6 :";
			this.Bezeichnung8.BackColor = System.Drawing.SystemColors.Control;
			this.Bezeichnung8.Cursor = System.Windows.Forms.Cursors.Default;
			this.Bezeichnung8.ForeColor = System.Drawing.Color.Black;
			point2 = (this.Bezeichnung8.Location = new System.Drawing.Point(17, 296));
			this.Bezeichnung8.Name = "Bezeichnung8";
			this.Bezeichnung8.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Bezeichnung8.Size = new System.Drawing.Size(65, 17));
			this.Bezeichnung8.TabIndex = 27;
			this.Bezeichnung8.Text = "Section 7 :";
			this.Bezeichnung9.BackColor = System.Drawing.SystemColors.Control;
			this.Bezeichnung9.Cursor = System.Windows.Forms.Cursors.Default;
			this.Bezeichnung9.ForeColor = System.Drawing.Color.Black;
			point2 = (this.Bezeichnung9.Location = new System.Drawing.Point(14, 332));
			this.Bezeichnung9.Name = "Bezeichnung9";
			this.Bezeichnung9.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Bezeichnung9.Size = new System.Drawing.Size(65, 17));
			this.Bezeichnung9.TabIndex = 26;
			this.Bezeichnung9.Text = "Section 8 :";
			this.Bezeichnung10.AutoSize = true;
			this.Bezeichnung10.BackColor = System.Drawing.SystemColors.Control;
			this.Bezeichnung10.Cursor = System.Windows.Forms.Cursors.Default;
			this.Bezeichnung10.ForeColor = System.Drawing.Color.Black;
			point2 = (this.Bezeichnung10.Location = new System.Drawing.Point(7, 19));
			this.Bezeichnung10.Name = "Bezeichnung10";
			this.Bezeichnung10.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Bezeichnung10.Size = new System.Drawing.Size(11, 13));
			this.Bezeichnung10.TabIndex = 25;
			this.Bezeichnung10.Text = " ";
			this.Bezeichnung10.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.Bezeichnung11.AutoSize = true;
			this.Bezeichnung11.BackColor = System.Drawing.SystemColors.Control;
			this.Bezeichnung11.Cursor = System.Windows.Forms.Cursors.Default;
			this.Bezeichnung11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.Bezeichnung11.ForeColor = System.Drawing.Color.Black;
			point2 = (this.Bezeichnung11.Location = new System.Drawing.Point(152, 19));
			this.Bezeichnung11.Name = "Bezeichnung11";
			this.Bezeichnung11.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Bezeichnung11.Size = new System.Drawing.Size(39, 13));
			this.Bezeichnung11.TabIndex = 24;
			this.Bezeichnung11.Text = "RhoG";
			this.Bezeichnung12.AutoSize = true;
			this.Bezeichnung12.BackColor = System.Drawing.SystemColors.Control;
			this.Bezeichnung12.Cursor = System.Windows.Forms.Cursors.Default;
			this.Bezeichnung12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.Bezeichnung12.ForeColor = System.Drawing.Color.Black;
			point2 = (this.Bezeichnung12.Location = new System.Drawing.Point(209, 19));
			this.Bezeichnung12.Name = "Bezeichnung12";
			this.Bezeichnung12.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Bezeichnung12.Size = new System.Drawing.Size(40, 13));
			this.Bezeichnung12.TabIndex = 23;
			this.Bezeichnung12.Text = "Vapor";
			this.Bezeichnung13.AutoSize = true;
			this.Bezeichnung13.BackColor = System.Drawing.SystemColors.Control;
			this.Bezeichnung13.Cursor = System.Windows.Forms.Cursors.Default;
			this.Bezeichnung13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.Bezeichnung13.ForeColor = System.Drawing.Color.Black;
			point2 = (this.Bezeichnung13.Location = new System.Drawing.Point(280, 19));
			this.Bezeichnung13.Name = "Bezeichnung13";
			this.Bezeichnung13.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Bezeichnung13.Size = new System.Drawing.Size(37, 13));
			this.Bezeichnung13.TabIndex = 22;
			this.Bezeichnung13.Text = "RhoL";
			this.Bezeichnung14.AutoSize = true;
			this.Bezeichnung14.BackColor = System.Drawing.SystemColors.Control;
			this.Bezeichnung14.Cursor = System.Windows.Forms.Cursors.Default;
			this.Bezeichnung14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.Bezeichnung14.ForeColor = System.Drawing.Color.Black;
			point2 = (this.Bezeichnung14.Location = new System.Drawing.Point(338, 19));
			this.Bezeichnung14.Name = "Bezeichnung14";
			this.Bezeichnung14.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Bezeichnung14.Size = new System.Drawing.Size(41, 13));
			this.Bezeichnung14.TabIndex = 21;
			this.Bezeichnung14.Text = "Liquid";
			this.Bezeichnung15.AutoSize = true;
			this.Bezeichnung15.BackColor = System.Drawing.SystemColors.Control;
			this.Bezeichnung15.Cursor = System.Windows.Forms.Cursors.Default;
			this.Bezeichnung15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.Bezeichnung15.ForeColor = System.Drawing.Color.Black;
			point2 = (this.Bezeichnung15.Location = new System.Drawing.Point(411, 19));
			this.Bezeichnung15.Name = "Bezeichnung15";
			this.Bezeichnung15.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Bezeichnung15.Size = new System.Drawing.Size(31, 13));
			this.Bezeichnung15.TabIndex = 20;
			this.Bezeichnung15.Text = "VisL";
			this.Bezeichnung16.AutoSize = true;
			this.Bezeichnung16.BackColor = System.Drawing.SystemColors.Control;
			this.Bezeichnung16.Cursor = System.Windows.Forms.Cursors.Default;
			this.Bezeichnung16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.Bezeichnung16.ForeColor = System.Drawing.Color.Black;
			point2 = (this.Bezeichnung16.Location = new System.Drawing.Point(528, 19));
			this.Bezeichnung16.Name = "Bezeichnung16";
			this.Bezeichnung16.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Bezeichnung16.Size = new System.Drawing.Size(60, 13));
			this.Bezeichnung16.TabIndex = 19;
			this.Bezeichnung16.Text = "STension";
			this.Bezeichnung1.BackColor = System.Drawing.SystemColors.Control;
			this.Bezeichnung1.Cursor = System.Windows.Forms.Cursors.Default;
			this.Bezeichnung1.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.Bezeichnung1.Location = new System.Drawing.Point(4, 35));
			this.Bezeichnung1.Name = "Bezeichnung1";
			this.Bezeichnung1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.Bezeichnung1.Size = new System.Drawing.Size(118, 17));
			this.Bezeichnung1.TabIndex = 18;
			this.Bezeichnung1.Text = "( Top = Stage 1 )";
			this.Bezeichnung1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.Bezeichnung1.Visible = false;
			this.AcceptButton = this.run1;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			size2 = (this.ClientSize = new System.Drawing.Size(644, 523));
			this.ControlBox = false;
			this.Controls.Add(this.Frame1);
			this.Controls.Add(this.Frame2);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.ForeColor = System.Drawing.SystemColors.WindowText;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.HelpProvider.SetHelpKeyword(this, "Overview");
			this.HelpProvider.SetHelpNavigator(this, System.Windows.Forms.HelpNavigator.KeywordIndex);
			point2 = (this.Location = new System.Drawing.Point(111, 150));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmImport";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.HelpProvider.SetShowHelp(this, true);
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Analyzing Aspen Output File";
			this.Frame2.ResumeLayout(false);
			this.Frame1.ResumeLayout(false);
			this.Frame1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.Grid1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.stufe).EndInit();
			this.ResumeLayout(false);
		}

		public frmImport(eImportFormat aImportFormat)
		{
			base.FormClosing += frmImport_FormClosing;
			lft = new double[301];
			dens_lft = new double[301];
			dens_vtt = new double[301];
			vis_lft = new double[301];
			vis_vtt = new double[301];
			surf_lft = new double[301];
			vtt = new string[301];
			vft = new string[301];
			fluidDatas = new CFluidData[21];
			geometryData = new CPackingGeometry[21];
			Internals = new CSectionInternals[21];
			mInitializing = true;
			mInitializing = true;
			InitializeComponent();
			MdiParent = FormAccess.FormMain();
			Grid1.WrapperMaxRows = 16;
			Grid1.RowTemplate.Height = 16;
			mImportFormat = aImportFormat;
			StartPosition = FormStartPosition.CenterScreen;
			checked
			{
				Left = (int)Math.Round((double)(Screen.PrimaryScreen.Bounds.Width - Width) / 2.0);
				Top = (int)Math.Round((double)(Screen.PrimaryScreen.Bounds.Height - Height) / 2.0);
				switch (mImportFormat)
				{
				case eImportFormat.ifAspen:
					Text = "Analyzing Aspen Output File";
					break;
				case eImportFormat.ifPro2:
					Text = "Analyzing PRO/II Output File";
					break;
				}
				HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
				mInitializing = false;
			}
		}

		public void SetGeometryData(Collection aSections)
		{
			checked
			{
				short num = (short)(Information.LBound(geometryData) + 1);
				short num2 = (short)Information.UBound(geometryData);
				short num3;
				for (num3 = num; num3 <= num2; num3 = (short)unchecked(num3 + 1))
				{
					geometryData[num3] = null;
					Internals[num3] = null;
				}
				num3 = 1;
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = aSections.GetEnumerator();
					while (enumerator.MoveNext())
					{
						CSection cSection = (CSection)enumerator.Current;
						if (cSection.SectionType == CSection.eSectionType.stPacking)
						{
							geometryData[num3] = cSection.PackingGeometryData;
							Internals[num3] = cSection.SectionInternals;
						}
						num3 = (short)(num3 + 1);
					}
				}
				finally
				{
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				materialMode = mdlSulcolGlobals.gProject.MaterialProvider.Mode;
			}
		}

		private void Clear_Click(object eventSender, EventArgs eventArgs)
		{
			ClearFields();
			stufe[1].Focus();
		}

		private void Column_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			short num5 = default(short);
			short num6 = default(short);
			short num7 = default(short);
			Microsoft.Office.Interop.Excel.Application application = default(Microsoft.Office.Interop.Excel.Application);
			Microsoft.Office.Interop.Excel.Application application2 = default(Microsoft.Office.Interop.Excel.Application);
			object objectValue = default(object);
			short num8 = default(short);
			short stages = default(short);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					checked
					{
						switch (try0000_dispatch)
						{
						default:
							num = 1;
							if (mInitializing)
							{
								goto end_IL_0000;
							}
							goto IL_0010;
						case 2334:
							{
								num2 = num;
								switch (num3)
								{
								case 1:
									break;
								default:
									goto end_IL_0000_2;
								}
								while (true)
								{
									int num4 = unchecked(num2 + 1);
									num2 = 0;
									switch (num4)
									{
									case 1:
										break;
									case 3:
									case 4:
										goto IL_0010;
									case 5:
										goto IL_001e;
									case 7:
									case 9:
										goto IL_0039;
									case 10:
										goto IL_0040;
									case 11:
										goto IL_0046;
									case 12:
										goto IL_0051;
									case 13:
										goto IL_005f;
									case 14:
										goto IL_0069;
									case 15:
										goto IL_00c6;
									case 16:
										goto IL_00cc;
									case 17:
									case 18:
										goto IL_00d4;
									case 19:
										goto IL_00dd;
									case 20:
										goto IL_0117;
									case 21:
										goto IL_0129;
									case 22:
										goto IL_0137;
									case 23:
										goto IL_0151;
									case 24:
										goto IL_019c;
									case 26:
										goto IL_01a4;
									case 27:
										goto IL_01a8;
									case 25:
									case 28:
									case 29:
										goto IL_01ae;
									case 30:
										goto IL_01be;
									case 31:
										goto IL_01ce;
									case 32:
										goto IL_0214;
									case 33:
										goto IL_0224;
									case 34:
										goto IL_0234;
									case 35:
										goto IL_027a;
									case 36:
										goto IL_02bb;
									case 37:
										goto IL_02cb;
									case 38:
										goto IL_02db;
									case 39:
										goto IL_0321;
									case 40:
										goto IL_0331;
									case 41:
										goto IL_0341;
									case 42:
										goto IL_0387;
									case 43:
										goto IL_0397;
									case 44:
										goto IL_03a7;
									case 45:
										goto IL_03ee;
									case 46:
										goto IL_03fe;
									case 47:
										goto IL_040e;
									case 48:
										goto IL_0455;
									case 49:
										goto IL_0465;
									case 50:
										goto IL_0475;
									case 51:
										goto IL_04bc;
									case 52:
										goto IL_04cf;
									case 53:
										goto IL_0507;
									case 54:
										goto IL_0544;
									case 55:
										goto IL_057c;
									case 56:
										goto IL_05b4;
									case 57:
										goto IL_05ed;
									case 58:
										goto IL_0626;
									case 59:
										goto IL_065f;
									case 60:
										goto IL_0670;
									case 61:
										goto IL_0673;
									case 62:
										goto IL_0683;
									case 63:
										goto IL_068a;
									case 64:
										goto IL_069e;
									case 65:
										goto IL_06ae;
									case 66:
										goto IL_06c4;
									case 68:
									case 69:
										goto IL_06d7;
									case 70:
										goto IL_06e3;
									case 71:
									case 72:
										goto IL_06ed;
									case 73:
										goto IL_06f9;
									case 74:
									case 75:
										goto IL_0703;
									case 76:
										goto IL_0717;
									case 77:
										goto IL_0727;
									case 78:
										goto IL_073d;
									case 79:
										goto IL_0749;
									case 80:
									case 81:
										goto IL_0753;
									case 82:
										goto IL_075f;
									case 6:
									case 67:
									case 83:
									case 84:
									case 85:
										goto end_IL_0000_3;
									case 87:
										num = 87;
										modErrorHandling.ErrorHandler("frmImportColumn_Click");
										goto case 88;
									case 88:
										num = 88;
										ProjectData.ClearProjectError();
										if (num2 != 0)
										{
											continue;
										}
										throw ProjectData.CreateProjectError(-2146828268);
									default:
										goto end_IL_0000_2;
									case 2:
									case 86:
									case 89:
										goto end_IL_0000;
									}
									break;
								}
								goto default;
							}
							IL_065f:
							num = 59;
							num5 = (short)unchecked(num5 + 1);
							goto IL_0668;
							IL_0010:
							num = 4;
							Grid1.PushCurrentCell();
							goto IL_001e;
							IL_001e:
							num = 5;
							switch (mImportFormat)
							{
							case eImportFormat.ifAspen:
								break;
							case eImportFormat.ifPro2:
								goto IL_06d7;
							default:
								goto end_IL_0000_3;
							}
							goto IL_0039;
							IL_06d7:
							num = 69;
							if (PRO2_version)
							{
								goto IL_06e3;
							}
							goto IL_06ed;
							IL_06e3:
							num = 70;
							PRO5();
							goto IL_06ed;
							IL_06ed:
							num = 72;
							if (!PRO2_version)
							{
								goto IL_06f9;
							}
							goto IL_0703;
							IL_06f9:
							num = 73;
							PRO55();
							goto IL_0703;
							IL_0703:
							num = 75;
							Bezeichnung10.Text = "Tray acc. frmImport/II:";
							goto IL_0717;
							IL_0717:
							num = 76;
							Bezeichnung1.Visible = true;
							goto IL_0727;
							IL_0727:
							num = 77;
							stufe[1].Focus();
							goto IL_073d;
							IL_073d:
							num = 78;
							if (PRO2_version)
							{
								goto IL_0749;
							}
							goto IL_0753;
							IL_0749:
							num = 79;
							mainunits();
							goto IL_0753;
							IL_0753:
							num = 81;
							if (PRO2_version)
							{
								break;
							}
							goto IL_075f;
							IL_075f:
							num = 82;
							mainunits55();
							break;
							IL_0039:
							num = 9;
							num6 = 2;
							goto IL_0040;
							IL_0040:
							num = 10;
							num7 = 1;
							goto IL_0046;
							IL_0046:
							num = 11;
							application = new ApplicationClass();
							goto IL_0051;
							IL_0051:
							num = 12;
							Cursor.Current = Cursors.WaitCursor;
							goto IL_005f;
							IL_005f:
							num = 13;
							ClearFields();
							goto IL_0069;
							IL_0069:
							num = 14;
							application.Workbooks.Open(Kolonne, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
							goto IL_00c6;
							IL_00c6:
							num = 15;
							num5 = 0;
							goto IL_00cc;
							IL_00cc:
							num = 16;
							application2 = application;
							goto IL_00d4;
							IL_00d4:
							num = 18;
							num5 = (short)(num5 + 1);
							goto IL_00dd;
							IL_00dd:
							num = 19;
							objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(application2.Cells[(short)unchecked(num6 + num5), num7], null, "Value", new object[0], null, null, null));
							goto IL_0117;
							IL_0117:
							num = 20;
							if (Strings.Len(RuntimeHelpers.GetObjectValue(objectValue)) != 0)
							{
								goto IL_00d4;
							}
							goto IL_0129;
							IL_0129:
							num = 21;
							Stages = (short)(num5 - 1);
							goto IL_0137;
							IL_0137:
							num = 22;
							totts.Text = Conversions.ToString(unchecked((int)Stages));
							goto IL_0151;
							IL_0151:
							num = 23;
							if (Operators.CompareString(Strings.Left(Conversions.ToString(NewLateBinding.LateGet(application2.Cells[1, num7 + 1], null, "Value", new object[0], null, null, null)), 4), "Temp", TextCompare: false) == 0)
							{
								goto IL_019c;
							}
							goto IL_01a4;
							IL_019c:
							num = 24;
							num8 = 2;
							goto IL_01ae;
							IL_01a4:
							num = 26;
							goto IL_01a8;
							IL_01a8:
							num = 27;
							num8 = 0;
							goto IL_01ae;
							IL_01ae:
							num = 29;
							Grid1.WrapperRow = 0;
							goto IL_01be;
							IL_01be:
							num = 30;
							Grid1.WrapperCol = 1;
							goto IL_01ce;
							IL_01ce:
							num = 31;
							Grid1.Text = Conversions.ToString(NewLateBinding.LateGet(application2.Cells[num6, (short)unchecked(num7 + num8) + 8], null, "Value", new object[0], null, null, null));
							goto IL_0214;
							IL_0214:
							num = 32;
							Grid1.WrapperRow = 0;
							goto IL_0224;
							IL_0224:
							num = 33;
							Grid1.WrapperCol = 2;
							goto IL_0234;
							IL_0234:
							num = 34;
							Grid1.Text = Conversions.ToString(NewLateBinding.LateGet(application2.Cells[num6, (short)unchecked(num7 + num8) + 1], null, "Value", new object[0], null, null, null));
							goto IL_027a;
							IL_027a:
							num = 35;
							ref_unit = Conversions.ToString(NewLateBinding.LateGet(application2.Cells[num6, (short)unchecked(num7 + num8) + 1], null, "Value", new object[0], null, null, null));
							goto IL_02bb;
							IL_02bb:
							num = 36;
							Grid1.WrapperRow = 0;
							goto IL_02cb;
							IL_02cb:
							num = 37;
							Grid1.WrapperCol = 3;
							goto IL_02db;
							IL_02db:
							num = 38;
							Grid1.Text = Conversions.ToString(NewLateBinding.LateGet(application2.Cells[num6, (short)unchecked(num7 + num8) + 7], null, "Value", new object[0], null, null, null));
							goto IL_0321;
							IL_0321:
							num = 39;
							Grid1.WrapperRow = 0;
							goto IL_0331;
							IL_0331:
							num = 40;
							Grid1.WrapperCol = 4;
							goto IL_0341;
							IL_0341:
							num = 41;
							Grid1.Text = Conversions.ToString(NewLateBinding.LateGet(application2.Cells[num6, (short)unchecked(num7 + num8) + 2], null, "Value", new object[0], null, null, null));
							goto IL_0387;
							IL_0387:
							num = 42;
							Grid1.WrapperRow = 0;
							goto IL_0397;
							IL_0397:
							num = 43;
							Grid1.WrapperCol = 5;
							goto IL_03a7;
							IL_03a7:
							num = 44;
							Grid1.Text = Conversions.ToString(NewLateBinding.LateGet(application2.Cells[num6, (short)unchecked(num7 + num8) + 9], null, "Value", new object[0], null, null, null));
							goto IL_03ee;
							IL_03ee:
							num = 45;
							Grid1.WrapperRow = 0;
							goto IL_03fe;
							IL_03fe:
							num = 46;
							Grid1.WrapperCol = 6;
							goto IL_040e;
							IL_040e:
							num = 47;
							Grid1.Text = Conversions.ToString(NewLateBinding.LateGet(application2.Cells[num6, (short)unchecked(num7 + num8) + 10], null, "Value", new object[0], null, null, null));
							goto IL_0455;
							IL_0455:
							num = 48;
							Grid1.WrapperRow = 0;
							goto IL_0465;
							IL_0465:
							num = 49;
							Grid1.WrapperCol = 7;
							goto IL_0475;
							IL_0475:
							num = 50;
							Grid1.Text = Conversions.ToString(NewLateBinding.LateGet(application2.Cells[num6, (short)unchecked(num7 + num8) + 11], null, "Value", new object[0], null, null, null));
							goto IL_04bc;
							IL_04bc:
							num = 51;
							stages = Stages;
							num5 = 1;
							goto IL_0668;
							IL_0668:
							if (num5 <= stages)
							{
								goto IL_04cf;
							}
							goto IL_0670;
							IL_0670:
							application2 = null;
							goto IL_0673;
							IL_0673:
							num = 61;
							application.Application.Quit();
							goto IL_0683;
							IL_0683:
							num = 62;
							application = null;
							goto IL_068a;
							IL_068a:
							num = 63;
							Bezeichnung10.Text = "Tray acc. frmImport ";
							goto IL_069e;
							IL_069e:
							num = 64;
							Bezeichnung1.Visible = true;
							goto IL_06ae;
							IL_06ae:
							num = 65;
							stufe[1].Focus();
							goto IL_06c4;
							IL_06c4:
							num = 66;
							Cursor.Current = Cursors.Default;
							break;
							IL_04cf:
							num = 52;
							lft[num5] = GetCellValueAsDoubleEmptyAsZero((Range)application2.Cells[(short)unchecked(num6 + num5), (short)unchecked(num7 + num8) + 1]);
							goto IL_0507;
							IL_0507:
							num = 53;
							vtt[num5] = Conversions.ToString(GetCellValueAsDoubleEmptyAsZero((Range)application2.Cells[(short)unchecked(num6 + num5), (short)unchecked(num7 + num8) + 2]));
							goto IL_0544;
							IL_0544:
							num = 54;
							dens_lft[num5] = GetCellValueAsDoubleEmptyAsZero((Range)application2.Cells[(short)unchecked(num6 + num5), (short)unchecked(num7 + num8) + 7]);
							goto IL_057c;
							IL_057c:
							num = 55;
							dens_vtt[num5] = GetCellValueAsDoubleEmptyAsZero((Range)application2.Cells[(short)unchecked(num6 + num5), (short)unchecked(num7 + num8) + 8]);
							goto IL_05b4;
							IL_05b4:
							num = 56;
							vis_lft[num5] = GetCellValueAsDoubleEmptyAsZero((Range)application2.Cells[(short)unchecked(num6 + num5), (short)unchecked(num7 + num8) + 9]);
							goto IL_05ed;
							IL_05ed:
							num = 57;
							vis_vtt[num5] = GetCellValueAsDoubleEmptyAsZero((Range)application2.Cells[(short)unchecked(num6 + num5), (short)unchecked(num7 + num8) + 10]);
							goto IL_0626;
							IL_0626:
							num = 58;
							surf_lft[num5] = GetCellValueAsDoubleEmptyAsZero((Range)application2.Cells[(short)unchecked(num6 + num5), (short)unchecked(num7 + num8) + 11]);
							goto IL_065f;
							end_IL_0000_3:
							break;
						}
						num = 85;
						Grid1.PopCurrentCell();
						break;
					}
					end_IL_0000_2:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 2334;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private double GetCellValueAsDoubleEmptyAsZero(Range aCell)
		{
			if (!double.TryParse(Conversions.ToString(aCell.get_Value((object)Missing.Value)), out var result))
			{
				return 0.0;
			}
			return result;
		}

		private void ClearFields()
		{
			short num = 1;
			checked
			{
				do
				{
					stufe[num].Text = string.Empty;
					num = (short)unchecked(num + 1);
				}
				while (num <= 16);
				Grid1.PushCurrentCell();
				num = 1;
				do
				{
					short num2 = 1;
					do
					{
						Grid1.WrapperCol = num;
						Grid1.WrapperRow = num2;
						Grid1.Text = string.Empty;
						num2 = (short)unchecked(num2 + 1);
					}
					while (num2 <= 16);
					num = (short)unchecked(num + 1);
				}
				while (num <= 8);
				Grid1.PopCurrentCell();
			}
		}

		private void Open1_Click(object eventSender, EventArgs eventArgs)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			string aTitle = default(string);
			int num2 = default(int);
			int num3 = default(int);
			string text = default(string);
			string aFilter = default(string);
			bool flag = default(bool);
			string text2 = default(string);
			string aFilter2 = default(string);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						aTitle = "Öffnen";
						goto IL_0009;
					case 1149:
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
									goto IL_0012;
								case 5:
								case 7:
									goto IL_002d;
								case 8:
									goto IL_0036;
								case 9:
									goto IL_0049;
								case 11:
								case 12:
									goto IL_005f;
								case 13:
									goto IL_006f;
								case 14:
									goto IL_007f;
								case 15:
									goto IL_0093;
								case 16:
									goto IL_00ae;
								case 17:
									goto IL_00b8;
								case 18:
									goto IL_00c6;
								case 19:
									goto IL_00e5;
								case 20:
									goto IL_00fc;
								case 21:
								case 22:
									goto IL_010c;
								case 24:
								case 25:
									goto IL_011f;
								case 26:
									goto IL_0133;
								case 27:
									goto IL_013d;
								case 28:
									goto IL_0148;
								case 29:
									goto IL_015d;
								case 31:
								case 32:
									goto IL_0173;
								case 33:
									goto IL_0183;
								case 34:
									goto IL_0197;
								case 35:
									goto IL_01a7;
								case 36:
									goto IL_01bb;
								case 39:
									goto IL_01c7;
								case 40:
									goto IL_01d2;
								case 41:
								case 42:
									goto IL_01ee;
								case 43:
									goto IL_01f9;
								case 44:
									goto IL_0217;
								case 46:
								case 47:
									goto IL_0220;
								case 48:
									goto IL_023b;
								case 49:
									goto IL_0246;
								case 50:
								case 51:
									goto IL_025c;
								case 37:
								case 38:
								case 45:
								case 52:
								case 53:
									goto IL_0268;
								case 54:
									goto IL_027b;
								case 55:
									goto IL_0287;
								case 56:
								case 57:
									goto IL_0291;
								case 58:
									goto IL_029d;
								case 59:
								case 60:
									goto IL_02a7;
								case 61:
									goto IL_02bd;
								case 62:
									goto IL_02d2;
								case 63:
									goto IL_02ea;
								case 64:
									goto end_IL_0000_2;
								case 68:
									num = 68;
									Cursor.Current = Cursors.Default;
									goto case 69;
								case 69:
									num = 69;
									modErrorHandling.ErrorHandler("frmImport.open1");
									goto case 70;
								case 70:
									num = 70;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 4:
								case 10:
								case 23:
								case 30:
								case 65:
								case 66:
								case 67:
								case 71:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_00e5:
						num = 19;
						if (Column.Items.Count > 0)
						{
							goto IL_00fc;
						}
						goto IL_010c;
						IL_0009:
						num = 2;
						text = string.Empty;
						goto IL_0012;
						IL_0012:
						num = 3;
						switch (mImportFormat)
						{
						case eImportFormat.ifAspen:
							break;
						case eImportFormat.ifPro2:
							goto IL_011f;
						default:
							goto end_IL_0000_3;
						}
						goto IL_002d;
						IL_011f:
						num = 25;
						Column.Items.Clear();
						goto IL_0133;
						IL_0133:
						num = 26;
						ClearFields();
						goto IL_013d;
						IL_013d:
						num = 27;
						aFilter = "Pro/II Output File (*.out)|*.out|All Files (*.*)|*.*";
						goto IL_0148;
						IL_0148:
						num = 28;
						mFileToOpen = mdlSulcolGlobals.ShowFileOpenDialog(aTitle, aFilter, 1);
						goto IL_015d;
						IL_015d:
						num = 29;
						if (string.IsNullOrEmpty(mFileToOpen))
						{
							goto end_IL_0000_3;
						}
						goto IL_0173;
						IL_0173:
						num = 32;
						Column.Visible = true;
						goto IL_0183;
						IL_0183:
						num = 33;
						Column.Text = "Choose Column !!";
						goto IL_0197;
						IL_0197:
						num = 34;
						PROii_version(mFileToOpen);
						goto IL_01a7;
						IL_01a7:
						num = 35;
						FileSystem.FileOpen(1, mFileToOpen, OpenMode.Input);
						goto IL_01bb;
						IL_01bb:
						num = 36;
						flag = false;
						goto IL_0268;
						IL_0268:
						num = 38;
						if (!flag && !FileSystem.EOF(1))
						{
							goto IL_01c7;
						}
						goto IL_027b;
						IL_00fc:
						num = 20;
						Column.SelectedIndex = 0;
						goto IL_010c;
						IL_01c7:
						num = 39;
						text2 = FileSystem.LineInput(1);
						goto IL_01d2;
						IL_01d2:
						num = 40;
						if (Operators.CompareString(Strings.Mid(text2, 10, 14), "COLUMN SUMMARY", TextCompare: false) == 0)
						{
							goto IL_01ee;
						}
						goto IL_0268;
						IL_01ee:
						num = 42;
						text2 = FileSystem.LineInput(1);
						goto IL_01f9;
						IL_01f9:
						num = 43;
						if (!text2.Contains("UNIT") && !text2.Contains("TRAY"))
						{
							goto IL_0217;
						}
						goto IL_0220;
						IL_010c:
						num = 22;
						Cursor.Current = Cursors.Default;
						goto end_IL_0000_3;
						IL_0217:
						num = 44;
						flag = true;
						goto IL_0268;
						IL_0220:
						num = 47;
						if (Operators.CompareString(Strings.Mid(text2, 12, 4), "UNIT", TextCompare: false) == 0)
						{
							goto IL_023b;
						}
						goto IL_025c;
						IL_023b:
						num = 48;
						text2 = text2.Trim();
						goto IL_0246;
						IL_0246:
						num = 49;
						Column.Items.Add(text2);
						goto IL_025c;
						IL_025c:
						num = 51;
						if (!FileSystem.EOF(1))
						{
							goto IL_01ee;
						}
						goto IL_0268;
						IL_027b:
						num = 54;
						if (PRO2_version)
						{
							goto IL_0287;
						}
						goto IL_0291;
						IL_0287:
						num = 55;
						text = " (Version < 5.5) ";
						goto IL_0291;
						IL_0291:
						num = 57;
						if (!PRO2_version)
						{
							goto IL_029d;
						}
						goto IL_02a7;
						IL_029d:
						num = 58;
						text = " (Version >= 5.5) ";
						goto IL_02a7;
						IL_02a7:
						num = 60;
						text = Strings.UCase(mFileToOpen) + text;
						goto IL_02bd;
						IL_02bd:
						num = 61;
						Text = "Analyzing the File: " + text;
						goto IL_02d2;
						IL_02d2:
						num = 62;
						FileSystem.FileClose(1);
						goto IL_02ea;
						IL_02ea:
						num = 63;
						if (Column.Items.Count <= 0)
						{
							goto end_IL_0000_3;
						}
						break;
						IL_002d:
						num = 7;
						aFilter2 = "Pro/II Output File (*.xls)|*.xls|All Files (*.*)|*.*";
						goto IL_0036;
						IL_0036:
						num = 8;
						mFileToOpen = mdlSulcolGlobals.ShowFileOpenDialog(aTitle, aFilter2, 1);
						goto IL_0049;
						IL_0049:
						num = 9;
						if (string.IsNullOrEmpty(mFileToOpen))
						{
							goto end_IL_0000_3;
						}
						goto IL_005f;
						IL_005f:
						num = 12;
						Kolonne = mFileToOpen;
						goto IL_006f;
						IL_006f:
						num = 13;
						Column.Visible = true;
						goto IL_007f;
						IL_007f:
						num = 14;
						Column.Items.Clear();
						goto IL_0093;
						IL_0093:
						num = 15;
						Column.Items.Add(Kolonne);
						goto IL_00ae;
						IL_00ae:
						num = 16;
						ClearFields();
						goto IL_00b8;
						IL_00b8:
						num = 17;
						Cursor.Current = Cursors.WaitCursor;
						goto IL_00c6;
						IL_00c6:
						num = 18;
						Text = "Analyzing frmImport Output File:" + Strings.UCase(mFileToOpen);
						goto IL_00e5;
						end_IL_0000_2:
						break;
					}
					num = 64;
					Column.SelectedIndex = 0;
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 1149;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private void quit_Click(object eventSender, EventArgs eventArgs)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			short num5 = default(short);
			short num7 = default(short);
			CSection cSection = default(CSection);
			CFluidData cFluidData = default(CFluidData);
			CPackingGeometry cPackingGeometry = default(CPackingGeometry);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					checked
					{
						short num6;
						switch (try0000_dispatch)
						{
						default:
							num = 1;
							if ((Operators.CompareString(Strings.Left(ref_unit, 7), "kg/hr", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(ref_unit, 7), "kg/sec", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(ref_unit, 7), "kg/h", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(text_unit, 7), "[KG/HR]", TextCompare: false) == 0))
							{
								goto IL_0070;
							}
							goto IL_0080;
						case 781:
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
									int num4 = unchecked(num2 + 1);
									num2 = 0;
									switch (num4)
									{
									case 1:
										break;
									case 2:
										goto IL_0070;
									case 4:
										goto IL_0080;
									case 5:
										goto IL_0083;
									case 3:
									case 6:
									case 7:
										goto IL_0091;
									case 8:
										goto IL_009a;
									case 9:
										goto IL_00a7;
									case 10:
										goto IL_00ce;
									case 12:
									case 13:
										goto IL_00e1;
									case 14:
										goto IL_00eb;
									case 15:
										goto IL_00f6;
									case 16:
										goto IL_0103;
									case 17:
										goto IL_0118;
									case 18:
										goto IL_0137;
									case 19:
										goto IL_0139;
									case 20:
										goto IL_0147;
									case 21:
										goto IL_015d;
									case 22:
										goto IL_0173;
									case 23:
										goto IL_0176;
									case 24:
										goto IL_0188;
									case 25:
										goto IL_019a;
									case 26:
										goto IL_01a8;
									case 27:
									case 28:
										goto IL_01ba;
									case 29:
										goto IL_01cf;
									case 30:
										goto IL_01e1;
									case 11:
									case 31:
										goto IL_01f1;
									case 32:
										goto end_IL_0000_2;
									case 35:
										num = 35;
										modErrorHandling.ErrorHandler("frmImport.quit");
										goto case 36;
									case 36:
										num = 36;
										ProjectData.ClearProjectError();
										if (num2 != 0)
										{
											continue;
										}
										throw ProjectData.CreateProjectError(-2146828268);
									case 37:
									case 38:
										num = 38;
										FileSystem.FileClose(1);
										goto end_IL_0000_3;
									default:
										goto end_IL_0000;
									case 33:
									case 34:
									case 39:
										goto end_IL_0000_3;
									}
									break;
								}
								goto default;
							}
							IL_01e1:
							num = 30;
							num5 = (short)unchecked(num5 + 1);
							goto IL_01ea;
							IL_0070:
							num = 2;
							mdlSulcolGlobals.UnitTypeModel.unitType = mdlSulcolGlobals.UnitType.SI;
							goto IL_0091;
							IL_0080:
							num = 4;
							goto IL_0083;
							IL_0083:
							num = 5;
							mdlSulcolGlobals.UnitTypeModel.unitType = mdlSulcolGlobals.UnitType.US;
							goto IL_0091;
							IL_0091:
							num = 7;
							Hide();
							goto IL_009a;
							IL_009a:
							num = 8;
							FormAccess.FormColConfigurator().ClearSections();
							goto IL_00a7;
							IL_00a7:
							num = 9;
							num6 = (short)(Information.LBound(fluidDatas) + 1);
							num7 = (short)Information.UBound(fluidDatas);
							num5 = num6;
							goto IL_01ea;
							IL_01ea:
							if (num5 <= num7)
							{
								goto IL_00ce;
							}
							goto IL_01f1;
							IL_00ce:
							num = 10;
							if (fluidDatas[num5] != null)
							{
								goto IL_00e1;
							}
							goto IL_01f1;
							IL_01f1:
							num = 31;
							if (materialMode == CMaterialProvider.eMaterialMode.UNDEF)
							{
								goto end_IL_0000_3;
							}
							break;
							IL_00e1:
							num = 13;
							cSection = new CSection();
							goto IL_00eb;
							IL_00eb:
							num = 14;
							cSection.Init(CSection.eSectionType.stPacking);
							goto IL_00f6;
							IL_00f6:
							num = 15;
							cFluidData = fluidDatas[num5];
							goto IL_0103;
							IL_0103:
							num = 16;
							cFluidData.FluidId = cSection.fluidData.FluidId;
							goto IL_0118;
							IL_0118:
							num = 17;
							cFluidData.FluidName.RawValue = cSection.fluidData.FluidName.RawValue;
							goto IL_0137;
							IL_0137:
							cFluidData = null;
							goto IL_0139;
							IL_0139:
							num = 19;
							cPackingGeometry = geometryData[num5];
							goto IL_0147;
							IL_0147:
							num = 20;
							cPackingGeometry.GeometryId = cSection.GeometryData.GeometryId;
							goto IL_015d;
							IL_015d:
							num = 21;
							cPackingGeometry.GeometryName = cSection.GeometryData.GeometryName;
							goto IL_0173;
							IL_0173:
							cPackingGeometry = null;
							goto IL_0176;
							IL_0176:
							num = 23;
							cSection.fluidData = fluidDatas[num5];
							goto IL_0188;
							IL_0188:
							num = 24;
							cSection.GeometryData = geometryData[num5];
							goto IL_019a;
							IL_019a:
							num = 25;
							if (Internals[num5] != null)
							{
								goto IL_01a8;
							}
							goto IL_01ba;
							IL_01a8:
							num = 26;
							cSection.SetSectionInternals(Internals[num5]);
							goto IL_01ba;
							IL_01ba:
							num = 28;
							mdlSulcolGlobals.gProject.SectionController.AddSection(cSection);
							goto IL_01cf;
							IL_01cf:
							num = 29;
							FormAccess.FormColConfigurator().AddPacking(cSection);
							goto IL_01e1;
							end_IL_0000_2:
							break;
						}
						num = 32;
						mdlSulcolGlobals.gProject.MaterialProvider.Mode = materialMode;
						break;
					}
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 781;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private void Run1_Click(object eventSender, EventArgs eventArgs)
		{
			switch (mImportFormat)
			{
			case eImportFormat.ifAspen:
				ReadAspenFile();
				break;
			case eImportFormat.ifPro2:
				ReadPro2File();
				break;
			}
		}

		private void stufe_KeyDown(object eventSender, KeyEventArgs eventArgs)
		{
			short num;
			short index;
			checked
			{
				num = (short)eventArgs.KeyCode;
				short num2 = (short)unchecked((int)eventArgs.KeyData / 65536);
				index = stufe.GetIndex((System.Windows.Forms.TextBox)eventSender);
			}
			if (!(num == 38 && index == 1))
			{
				if (num == 38 && index > 1)
				{
					stufe[checked((short)(index - 1))].Focus();
				}
				if (num == 40 && index < 16)
				{
					stufe[checked((short)(index + 1))].Focus();
				}
			}
		}

		private void ReadAspenFile()
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			short num5 = default(short);
			short num7 = default(short);
			short num8 = default(short);
			short num9 = default(short);
			short num10 = default(short);
			int num11 = default(int);
			short num12 = default(short);
			string newKey = default(string);
			short num13 = default(short);
			double num14 = default(double);
			short num15 = default(short);
			short num16 = default(short);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					checked
					{
						short num6;
						switch (try0000_dispatch)
						{
						default:
							num = 1;
							if (Strings.Len(Kolonne) == 0)
							{
								goto IL_0011;
							}
							goto IL_0026;
						case 5618:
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
									int num4 = unchecked(num2 + 1);
									num2 = 0;
									switch (num4)
									{
									case 1:
										break;
									case 2:
										goto IL_0011;
									case 4:
									case 5:
										goto IL_0026;
									case 6:
										goto IL_004a;
									case 7:
										goto IL_0056;
									case 8:
										goto IL_0063;
									case 9:
										goto IL_0071;
									case 10:
										goto IL_0077;
									case 11:
										goto IL_007e;
									case 12:
										goto IL_008f;
									case 13:
										goto IL_009f;
									case 14:
										goto IL_00b3;
									case 15:
										goto IL_00c3;
									case 16:
										goto IL_00d1;
									case 17:
										goto IL_00d7;
									case 18:
										goto IL_00f7;
									case 19:
									case 20:
										goto IL_0111;
									case 21:
										goto IL_011f;
									case 22:
										goto IL_0125;
									case 23:
										goto IL_014b;
									case 24:
										goto IL_0167;
									case 25:
										goto IL_016f;
									case 27:
									case 28:
										goto IL_018e;
									case 29:
										goto IL_01b2;
									case 30:
										goto IL_01c3;
									case 31:
										goto IL_01dd;
									case 33:
									case 34:
										goto IL_01f8;
									case 35:
										goto IL_0200;
									case 37:
										goto IL_0208;
									case 38:
										goto IL_020c;
									case 36:
									case 39:
									case 40:
										goto IL_0230;
									case 41:
										goto IL_023f;
									case 42:
										goto IL_0250;
									case 43:
										goto IL_026a;
									case 45:
									case 46:
										goto IL_0285;
									case 47:
										goto IL_02a7;
									case 48:
										goto IL_02b3;
									case 49:
										goto IL_02bc;
									case 50:
										goto IL_02d8;
									case 51:
										goto IL_02e6;
									case 52:
										goto IL_02fb;
									case 53:
										goto IL_030c;
									case 54:
									case 55:
										goto IL_0322;
									case 56:
										goto IL_0329;
									case 57:
										goto IL_0331;
									case 58:
										goto IL_0341;
									case 59:
										goto IL_0352;
									case 61:
									case 63:
										goto IL_0380;
									case 64:
										goto IL_038a;
									case 66:
										goto IL_039b;
									case 67:
										goto IL_039f;
									case 65:
									case 68:
									case 69:
										goto IL_03b0;
									case 70:
										goto IL_03d0;
									case 72:
										goto IL_0416;
									case 73:
										goto IL_041a;
									case 71:
									case 74:
									case 75:
										goto IL_042c;
									case 77:
									case 79:
										goto IL_0476;
									case 81:
									case 82:
										goto IL_0499;
									case 85:
									case 86:
										goto IL_04bc;
									case 87:
										goto IL_04c6;
									case 89:
										goto IL_04dc;
									case 90:
										goto IL_04e0;
									case 88:
									case 91:
									case 92:
										goto IL_04f6;
									case 93:
										goto IL_0516;
									case 95:
										goto IL_055c;
									case 96:
										goto IL_0560;
									case 94:
									case 97:
									case 98:
										goto IL_0572;
									case 100:
									case 102:
										goto IL_05bc;
									case 104:
									case 105:
										goto IL_05dc;
									case 99:
									case 103:
									case 106:
									case 107:
										goto IL_05fa;
									case 108:
										goto IL_060a;
									case 109:
										goto IL_061a;
									case 110:
										goto IL_063a;
									case 112:
									case 114:
										goto IL_0684;
									case 116:
									case 117:
										goto IL_06a4;
									case 121:
									case 122:
										goto IL_06c7;
									case 123:
										goto IL_06d1;
									case 125:
										goto IL_06e2;
									case 126:
										goto IL_06e6;
									case 124:
									case 127:
									case 128:
										goto IL_06f7;
									case 129:
										goto IL_071a;
									case 131:
										goto IL_0763;
									case 132:
										goto IL_076a;
									case 130:
									case 133:
									case 134:
										goto IL_077f;
									case 136:
									case 138:
										goto IL_07cc;
									case 140:
									case 141:
										goto IL_07f2;
									case 144:
									case 145:
										goto IL_0818;
									case 146:
										goto IL_0825;
									case 148:
										goto IL_0839;
									case 149:
										goto IL_0840;
									case 147:
									case 150:
									case 151:
										goto IL_0854;
									case 152:
										goto IL_0877;
									case 154:
										goto IL_08c0;
									case 155:
										goto IL_08c7;
									case 153:
									case 156:
									case 157:
										goto IL_08dc;
									case 159:
									case 161:
										goto IL_0929;
									case 163:
									case 164:
										goto IL_094c;
									case 158:
									case 162:
									case 165:
									case 166:
										goto IL_096d;
									case 167:
										goto IL_0980;
									case 168:
										goto IL_0993;
									case 169:
										goto IL_09b6;
									case 171:
									case 173:
										goto IL_0a03;
									case 175:
									case 176:
										goto IL_0a30;
									case 180:
									case 181:
										goto IL_0a60;
									case 182:
										goto IL_0a6d;
									case 184:
										goto IL_0a81;
									case 185:
										goto IL_0a88;
									case 183:
									case 186:
									case 187:
										goto IL_0a9c;
									case 188:
										goto IL_0abf;
									case 190:
									case 192:
										goto IL_0b0c;
									case 194:
									case 195:
										goto IL_0b2f;
									case 189:
									case 193:
									case 196:
									case 197:
										goto IL_0b50;
									case 198:
										goto IL_0b63;
									case 199:
										goto IL_0b76;
									case 200:
										goto IL_0b99;
									case 202:
									case 204:
										goto IL_0be6;
									case 206:
									case 207:
										goto IL_0c13;
									case 211:
									case 212:
										goto IL_0c43;
									case 213:
										goto IL_0c50;
									case 215:
										goto IL_0c64;
									case 216:
										goto IL_0c6b;
									case 214:
									case 217:
									case 218:
										goto IL_0c7f;
									case 219:
										goto IL_0ca2;
									case 221:
									case 223:
										goto IL_0cef;
									case 225:
									case 226:
										goto IL_0d12;
									case 220:
									case 224:
									case 227:
									case 228:
										goto IL_0d33;
									case 229:
										goto IL_0d46;
									case 230:
										goto IL_0d59;
									case 231:
										goto IL_0d7c;
									case 233:
									case 235:
										goto IL_0dc9;
									case 237:
									case 238:
										goto IL_0df6;
									case 242:
									case 243:
										goto IL_0e26;
									case 244:
										goto IL_0e33;
									case 246:
										goto IL_0e47;
									case 247:
										goto IL_0e4e;
									case 245:
									case 248:
									case 249:
										goto IL_0e62;
									case 250:
										goto IL_0e85;
									case 252:
									case 254:
										goto IL_0ed2;
									case 256:
									case 257:
										goto IL_0ef5;
									case 251:
									case 255:
									case 258:
									case 259:
										goto IL_0f16;
									case 260:
										goto IL_0f29;
									case 261:
										goto IL_0f3c;
									case 262:
										goto IL_0f5f;
									case 264:
									case 266:
										goto IL_0fac;
									case 268:
									case 269:
										goto IL_0fd9;
									case 60:
									case 76:
									case 80:
									case 83:
									case 84:
									case 111:
									case 115:
									case 118:
									case 119:
									case 120:
									case 135:
									case 139:
									case 142:
									case 143:
									case 170:
									case 174:
									case 177:
									case 178:
									case 179:
									case 201:
									case 205:
									case 208:
									case 209:
									case 210:
									case 232:
									case 236:
									case 239:
									case 240:
									case 241:
									case 263:
									case 267:
									case 270:
									case 271:
									case 272:
									case 273:
										goto IL_1004;
									case 274:
									case 275:
										goto IL_101a;
									case 26:
									case 32:
									case 44:
									case 276:
										goto IL_102e;
									case 277:
										goto IL_1038;
									case 278:
										goto IL_1060;
									case 279:
										goto IL_1072;
									case 280:
									case 281:
										goto IL_1087;
									case 282:
										goto IL_10dd;
									case 283:
										goto IL_10eb;
									case 284:
										goto IL_1102;
									case 285:
										goto end_IL_0000_2;
									case 287:
										num = 287;
										modErrorHandling.ErrorHandler("frmImport.run1");
										goto case 288;
									case 288:
										num = 288;
										ProjectData.ClearProjectError();
										if (num2 != 0)
										{
											continue;
										}
										throw ProjectData.CreateProjectError(-2146828268);
									default:
										goto end_IL_0000;
									case 3:
									case 286:
									case 289:
										goto end_IL_0000_3;
									}
									break;
								}
								goto default;
							}
							IL_0056:
							num = 7;
							num5 = (short)unchecked(num5 + 1);
							goto IL_005e;
							IL_0011:
							num = 2;
							Interaction.MsgBox("You have not yet selected a file");
							goto end_IL_0000_3;
							IL_0026:
							num = 5;
							num6 = (short)(Information.LBound(fluidDatas) + 1);
							num7 = (short)Information.UBound(fluidDatas);
							num5 = num6;
							goto IL_005e;
							IL_005e:
							if (num5 <= num7)
							{
								goto IL_004a;
							}
							goto IL_0063;
							IL_0063:
							num = 8;
							Grid1.PushCurrentCell();
							goto IL_0071;
							IL_0071:
							num = 9;
							num5 = 1;
							goto IL_0077;
							IL_0077:
							num = 10;
							num8 = 1;
							goto IL_007e;
							IL_007e:
							num = 11;
							Grid1.WrapperCol = num8;
							goto IL_008f;
							IL_008f:
							num = 12;
							Grid1.WrapperRow = num5;
							goto IL_009f;
							IL_009f:
							num = 13;
							Grid1.Text = string.Empty;
							goto IL_00b3;
							IL_00b3:
							num = 14;
							num8 = (short)unchecked(num8 + 1);
							if (num8 <= 8)
							{
								goto IL_007e;
							}
							goto IL_00c3;
							IL_00c3:
							num = 15;
							num5 = (short)unchecked(num5 + 1);
							if (num5 <= 16)
							{
								goto IL_0077;
							}
							goto IL_00d1;
							IL_00d1:
							num = 16;
							num5 = 2;
							goto IL_00d7;
							IL_00d7:
							num = 17;
							if (Strings.Len(stufe[(short)(num5 - 1)].Text) == 0)
							{
								goto IL_00f7;
							}
							goto IL_0111;
							IL_00f7:
							num = 18;
							stufe[num5].Text = string.Empty;
							goto IL_0111;
							IL_0111:
							num = 20;
							num5 = (short)unchecked(num5 + 1);
							if (num5 <= 16)
							{
								goto IL_00d7;
							}
							goto IL_011f;
							IL_011f:
							num = 21;
							num5 = 1;
							goto IL_0125;
							IL_0125:
							num = 22;
							num9 = (short)Math.Round(Conversion.Int(Conversion.Val(stufe[num5].Text)));
							goto IL_014b;
							IL_014b:
							num = 23;
							stufe[num5].Text = num9.ToString();
							goto IL_0167;
							IL_0167:
							num = 24;
							if (num9 == 0)
							{
								goto IL_016f;
							}
							goto IL_018e;
							IL_016f:
							num = 25;
							stufe[num5].Text = string.Empty;
							goto IL_102e;
							IL_018e:
							num = 28;
							if ((num9 < 2) | ((double)num9 > Conversion.Val(Strings.Trim(totts.Text))))
							{
								goto IL_01b2;
							}
							goto IL_01f8;
							IL_01b2:
							num = 29;
							Interaction.MsgBox("Input error(Check stage number!!)");
							goto IL_01c3;
							IL_01c3:
							num = 30;
							stufe[num5].Text = "??";
							goto IL_01dd;
							IL_01dd:
							num = 31;
							stufe[num5].Focus();
							goto IL_102e;
							IL_01f8:
							num = 34;
							if (num5 == 1)
							{
								goto IL_0200;
							}
							goto IL_0208;
							IL_0200:
							num = 35;
							num10 = 1;
							goto IL_0230;
							IL_0208:
							num = 37;
							goto IL_020c;
							IL_020c:
							num = 38;
							num10 = (short)Math.Round(Conversion.Val(stufe[(short)(num5 - 1)].Text));
							goto IL_0230;
							IL_0230:
							num = 40;
							if (unchecked(num5 > 1 && num10 > num9))
							{
								goto IL_023f;
							}
							goto IL_0285;
							IL_023f:
							num = 41;
							Interaction.MsgBox("Input error (Check stages number!)");
							goto IL_0250;
							IL_0250:
							num = 42;
							stufe[num5].Text = "??";
							goto IL_026a;
							IL_026a:
							num = 43;
							stufe[num5].Focus();
							goto IL_102e;
							IL_0285:
							num = 46;
							num11 = (int)Math.Round(Conversion.Val(stufe[num5].Text));
							goto IL_02a7;
							IL_02a7:
							num = 47;
							if (num11 > 0)
							{
								goto IL_02b3;
							}
							goto IL_101a;
							IL_02b3:
							num = 48;
							num12 = (short)(num5 + 1);
							goto IL_02bc;
							IL_02bc:
							num = 49;
							num12 = (short)Math.Round(Conversion.Fix((double)num12 / 2.0));
							goto IL_02d8;
							IL_02d8:
							num = 50;
							if (fluidDatas[num12] == null)
							{
								goto IL_02e6;
							}
							goto IL_0322;
							IL_02e6:
							num = 51;
							newKey = CProject.KeyProvider.GetNewKey("Fluid");
							goto IL_02fb;
							IL_02fb:
							num = 52;
							fluidDatas[num12] = new CFluidData();
							goto IL_030c;
							IL_030c:
							num = 53;
							fluidDatas[num12].Init(newKey, newKey, CSection.eSectionType.stPacking);
							goto IL_0322;
							IL_0322:
							num = 55;
							num8 = 1;
							goto IL_0329;
							IL_0329:
							num = 56;
							num13 = num8;
							goto IL_0331;
							IL_0331:
							num = 57;
							Grid1.WrapperRow = num5;
							goto IL_0341;
							IL_0341:
							num = 58;
							Grid1.WrapperCol = num8;
							goto IL_0352;
							IL_0352:
							num = 59;
							switch (num13 - 1)
							{
							case 0:
								break;
							case 1:
								goto IL_04bc;
							case 2:
								goto IL_06c7;
							case 3:
								goto IL_0818;
							case 4:
								goto IL_0a60;
							case 5:
								goto IL_0c43;
							case 6:
								goto IL_0e26;
							default:
								goto IL_1004;
							}
							goto IL_0380;
							IL_0e26:
							num = 243;
							if (unchecked(num5 % 2) == 0)
							{
								goto IL_0e33;
							}
							goto IL_0e47;
							IL_0e33:
							num = 244;
							num14 = surf_lft[num11];
							goto IL_0e62;
							IL_0e47:
							num = 246;
							goto IL_0e4e;
							IL_0e4e:
							num = 247;
							num14 = surf_lft[num11 - 1];
							goto IL_0e62;
							IL_0e62:
							num = 249;
							Grid1.Text = Strings.Format(num14, "#0.#####");
							goto IL_0e85;
							IL_0e85:
							num = 250;
							switch (num5)
							{
							case 1:
							case 3:
							case 5:
							case 7:
							case 9:
							case 11:
							case 13:
							case 15:
								break;
							default:
								goto IL_0ef5;
							}
							goto IL_0ed2;
							IL_0ef5:
							num = 257;
							fluidDatas[num12].get_Alignment(CSection.eAlignment.eaBottom).Sigma.SI = num14;
							goto IL_0f16;
							IL_0ed2:
							num = 254;
							fluidDatas[num12].get_Alignment(CSection.eAlignment.eaTop).Sigma.SI = num14;
							goto IL_0f16;
							IL_0f16:
							num = 259;
							Grid1.WrapperCol = 7;
							goto IL_0f29;
							IL_0f29:
							num = 260;
							Grid1.WrapperRow = 0;
							goto IL_0f3c;
							IL_0f3c:
							num = 261;
							if (Operators.CompareString(Grid1.Text, "N/m", TextCompare: false) == 0)
							{
								goto IL_0f5f;
							}
							goto IL_1004;
							IL_0f5f:
							num = 262;
							switch (num5)
							{
							case 1:
							case 3:
							case 5:
							case 7:
							case 9:
							case 11:
							case 13:
							case 15:
								break;
							default:
								goto IL_0fd9;
							}
							goto IL_0fac;
							IL_0fd9:
							num = 269;
							fluidDatas[num12].get_Alignment(CSection.eAlignment.eaBottom).Sigma.SI = 1000.0 * num14;
							goto IL_1004;
							IL_0fac:
							num = 266;
							fluidDatas[num12].get_Alignment(CSection.eAlignment.eaTop).Sigma.SI = 1000.0 * num14;
							goto IL_1004;
							IL_0c43:
							num = 212;
							if (unchecked(num5 % 2) == 0)
							{
								goto IL_0c50;
							}
							goto IL_0c64;
							IL_0c50:
							num = 213;
							num14 = vis_vtt[num11];
							goto IL_0c7f;
							IL_0c64:
							num = 215;
							goto IL_0c6b;
							IL_0c6b:
							num = 216;
							num14 = vis_vtt[num11 - 1];
							goto IL_0c7f;
							IL_0c7f:
							num = 218;
							Grid1.Text = Strings.Format(num14, "#0.#####");
							goto IL_0ca2;
							IL_0ca2:
							num = 219;
							switch (num5)
							{
							case 1:
							case 3:
							case 5:
							case 7:
							case 9:
							case 11:
							case 13:
							case 15:
								break;
							default:
								goto IL_0d12;
							}
							goto IL_0cef;
							IL_0d12:
							num = 226;
							fluidDatas[num12].get_Alignment(CSection.eAlignment.eaBottom).EtaG.SI = num14;
							goto IL_0d33;
							IL_0cef:
							num = 223;
							fluidDatas[num12].get_Alignment(CSection.eAlignment.eaTop).EtaG.SI = num14;
							goto IL_0d33;
							IL_0d33:
							num = 228;
							Grid1.WrapperCol = 6;
							goto IL_0d46;
							IL_0d46:
							num = 229;
							Grid1.WrapperRow = 0;
							goto IL_0d59;
							IL_0d59:
							num = 230;
							if (Operators.CompareString(Grid1.Text, "N-sec/sqm", TextCompare: false) == 0)
							{
								goto IL_0d7c;
							}
							goto IL_1004;
							IL_0d7c:
							num = 231;
							switch (num5)
							{
							case 1:
							case 3:
							case 5:
							case 7:
							case 9:
							case 11:
							case 13:
							case 15:
								break;
							default:
								goto IL_0df6;
							}
							goto IL_0dc9;
							IL_0df6:
							num = 238;
							fluidDatas[num12].get_Alignment(CSection.eAlignment.eaBottom).EtaG.SI = 1000.0 * num14;
							goto IL_1004;
							IL_0dc9:
							num = 235;
							fluidDatas[num12].get_Alignment(CSection.eAlignment.eaTop).EtaG.SI = 1000.0 * num14;
							goto IL_1004;
							IL_0a60:
							num = 181;
							if (unchecked(num5 % 2) == 0)
							{
								goto IL_0a6d;
							}
							goto IL_0a81;
							IL_0a6d:
							num = 182;
							num14 = vis_lft[num11];
							goto IL_0a9c;
							IL_0a81:
							num = 184;
							goto IL_0a88;
							IL_0a88:
							num = 185;
							num14 = vis_lft[num11 - 1];
							goto IL_0a9c;
							IL_0a9c:
							num = 187;
							Grid1.Text = Strings.Format(num14, "#0.#####");
							goto IL_0abf;
							IL_0abf:
							num = 188;
							switch (num5)
							{
							case 1:
							case 3:
							case 5:
							case 7:
							case 9:
							case 11:
							case 13:
							case 15:
								break;
							default:
								goto IL_0b2f;
							}
							goto IL_0b0c;
							IL_0b2f:
							num = 195;
							fluidDatas[num12].get_Alignment(CSection.eAlignment.eaBottom).EtaL.SI = num14;
							goto IL_0b50;
							IL_0b0c:
							num = 192;
							fluidDatas[num12].get_Alignment(CSection.eAlignment.eaTop).EtaL.SI = num14;
							goto IL_0b50;
							IL_0b50:
							num = 197;
							Grid1.WrapperCol = 5;
							goto IL_0b63;
							IL_0b63:
							num = 198;
							Grid1.WrapperRow = 0;
							goto IL_0b76;
							IL_0b76:
							num = 199;
							if (Operators.CompareString(Grid1.Text, "N-sec/sqm", TextCompare: false) == 0)
							{
								goto IL_0b99;
							}
							goto IL_1004;
							IL_0b99:
							num = 200;
							switch (num5)
							{
							case 1:
							case 3:
							case 5:
							case 7:
							case 9:
							case 11:
							case 13:
							case 15:
								break;
							default:
								goto IL_0c13;
							}
							goto IL_0be6;
							IL_0c13:
							num = 207;
							fluidDatas[num12].get_Alignment(CSection.eAlignment.eaBottom).EtaL.SI = 1000.0 * num14;
							goto IL_1004;
							IL_0be6:
							num = 204;
							fluidDatas[num12].get_Alignment(CSection.eAlignment.eaTop).EtaL.SI = 1000.0 * num14;
							goto IL_1004;
							IL_0818:
							num = 145;
							if (unchecked(num5 % 2) == 0)
							{
								goto IL_0825;
							}
							goto IL_0839;
							IL_0825:
							num = 146;
							num14 = lft[num11];
							goto IL_0854;
							IL_0839:
							num = 148;
							goto IL_0840;
							IL_0840:
							num = 149;
							num14 = lft[num11 - 1];
							goto IL_0854;
							IL_0854:
							num = 151;
							Grid1.Text = Strings.Format(num14, "####0.###");
							goto IL_0877;
							IL_0877:
							num = 152;
							if (!((Operators.CompareString(ref_unit, "kg/hr", TextCompare: false) == 0) | (Operators.CompareString(ref_unit, "kg/sec", TextCompare: false) == 0) | (Operators.CompareString(ref_unit, "kg/h", TextCompare: false) == 0)))
							{
								goto IL_08c0;
							}
							goto IL_08dc;
							IL_08c0:
							num = 154;
							goto IL_08c7;
							IL_08c7:
							num = 155;
							num14 *= 0.45359237;
							goto IL_08dc;
							IL_08dc:
							num = 157;
							switch (num5)
							{
							case 1:
							case 3:
							case 5:
							case 7:
							case 9:
							case 11:
							case 13:
							case 15:
								break;
							default:
								goto IL_094c;
							}
							goto IL_0929;
							IL_094c:
							num = 164;
							fluidDatas[num12].get_Alignment(CSection.eAlignment.eaBottom).FlowL.SI = num14;
							goto IL_096d;
							IL_0929:
							num = 161;
							fluidDatas[num12].get_Alignment(CSection.eAlignment.eaTop).FlowL.SI = num14;
							goto IL_096d;
							IL_096d:
							num = 166;
							Grid1.WrapperCol = 4;
							goto IL_0980;
							IL_0980:
							num = 167;
							Grid1.WrapperRow = 0;
							goto IL_0993;
							IL_0993:
							num = 168;
							if (Operators.CompareString(Grid1.Text, "kg/sec", TextCompare: false) == 0)
							{
								goto IL_09b6;
							}
							goto IL_1004;
							IL_09b6:
							num = 169;
							switch (num5)
							{
							case 1:
							case 3:
							case 5:
							case 7:
							case 9:
							case 11:
							case 13:
							case 15:
								break;
							default:
								goto IL_0a30;
							}
							goto IL_0a03;
							IL_0a30:
							num = 176;
							fluidDatas[num12].get_Alignment(CSection.eAlignment.eaBottom).FlowL.SI = 3600.0 * num14;
							goto IL_1004;
							IL_0a03:
							num = 173;
							fluidDatas[num12].get_Alignment(CSection.eAlignment.eaTop).FlowL.SI = 3600.0 * num14;
							goto IL_1004;
							IL_06c7:
							num = 122;
							if (unchecked(num5 % 2) == 0)
							{
								goto IL_06d1;
							}
							goto IL_06e2;
							IL_06d1:
							num = 123;
							num14 = dens_lft[num11];
							goto IL_06f7;
							IL_06e2:
							num = 125;
							goto IL_06e6;
							IL_06e6:
							num = 126;
							num14 = dens_lft[num11 - 1];
							goto IL_06f7;
							IL_06f7:
							num = 128;
							Grid1.Text = Strings.Format(num14, "####0.###");
							goto IL_071a;
							IL_071a:
							num = 129;
							if (!((Operators.CompareString(ref_unit, "kg/hr", TextCompare: false) == 0) | (Operators.CompareString(ref_unit, "kg/sec", TextCompare: false) == 0) | (Operators.CompareString(ref_unit, "kg/h", TextCompare: false) == 0)))
							{
								goto IL_0763;
							}
							goto IL_077f;
							IL_0763:
							num = 131;
							goto IL_076a;
							IL_076a:
							num = 132;
							num14 *= 16.01848396;
							goto IL_077f;
							IL_077f:
							num = 134;
							switch (num5)
							{
							case 1:
							case 3:
							case 5:
							case 7:
							case 9:
							case 11:
							case 13:
							case 15:
								break;
							default:
								goto IL_07f2;
							}
							goto IL_07cc;
							IL_07f2:
							num = 141;
							fluidDatas[num12].get_Alignment(CSection.eAlignment.eaBottom).RhoL.SI = num14;
							goto IL_1004;
							IL_07cc:
							num = 138;
							fluidDatas[num12].get_Alignment(CSection.eAlignment.eaTop).RhoL.SI = num14;
							goto IL_1004;
							IL_04bc:
							num = 86;
							if (unchecked(num5 % 2) == 0)
							{
								goto IL_04c6;
							}
							goto IL_04dc;
							IL_04c6:
							num = 87;
							num14 = Conversions.ToDouble(vtt[num11]);
							goto IL_04f6;
							IL_04dc:
							num = 89;
							goto IL_04e0;
							IL_04e0:
							num = 90;
							num14 = Conversions.ToDouble(vtt[num11 - 1]);
							goto IL_04f6;
							IL_04f6:
							num = 92;
							Grid1.Text = Strings.Format(num14, "#####0.###");
							goto IL_0516;
							IL_0516:
							num = 93;
							if (!((Operators.CompareString(ref_unit, "kg/hr", TextCompare: false) == 0) | (Operators.CompareString(ref_unit, "kg/sec", TextCompare: false) == 0) | (Operators.CompareString(ref_unit, "kg/h", TextCompare: false) == 0)))
							{
								goto IL_055c;
							}
							goto IL_0572;
							IL_055c:
							num = 95;
							goto IL_0560;
							IL_0560:
							num = 96;
							num14 *= 0.45359237;
							goto IL_0572;
							IL_0572:
							num = 98;
							switch (num5)
							{
							case 1:
							case 3:
							case 5:
							case 7:
							case 9:
							case 11:
							case 13:
							case 15:
								break;
							default:
								goto IL_05dc;
							}
							goto IL_05bc;
							IL_05dc:
							num = 105;
							fluidDatas[num12].get_Alignment(CSection.eAlignment.eaBottom).FlowG.SI = num14;
							goto IL_05fa;
							IL_05bc:
							num = 102;
							fluidDatas[num12].get_Alignment(CSection.eAlignment.eaTop).FlowG.SI = num14;
							goto IL_05fa;
							IL_05fa:
							num = 107;
							Grid1.WrapperCol = 2;
							goto IL_060a;
							IL_060a:
							num = 108;
							Grid1.WrapperRow = 1;
							goto IL_061a;
							IL_061a:
							num = 109;
							if (Operators.CompareString(Grid1.Text, "kg/sec", TextCompare: false) == 0)
							{
								goto IL_063a;
							}
							goto IL_1004;
							IL_063a:
							num = 110;
							switch (num5)
							{
							case 1:
							case 3:
							case 5:
							case 7:
							case 9:
							case 11:
							case 13:
							case 15:
								break;
							default:
								goto IL_06a4;
							}
							goto IL_0684;
							IL_06a4:
							num = 117;
							fluidDatas[num12].get_Alignment(CSection.eAlignment.eaBottom).FlowG.SI = num14;
							goto IL_1004;
							IL_0684:
							num = 114;
							fluidDatas[num12].get_Alignment(CSection.eAlignment.eaTop).FlowG.SI = num14;
							goto IL_1004;
							IL_0380:
							num = 63;
							if (unchecked(num5 % 2) == 0)
							{
								goto IL_038a;
							}
							goto IL_039b;
							IL_038a:
							num = 64;
							num14 = dens_vtt[num11];
							goto IL_03b0;
							IL_039b:
							num = 66;
							goto IL_039f;
							IL_039f:
							num = 67;
							num14 = dens_vtt[num11 - 1];
							goto IL_03b0;
							IL_03b0:
							num = 69;
							Grid1.Text = Strings.Format(num14, "####0.###");
							goto IL_03d0;
							IL_03d0:
							num = 70;
							if (!((Operators.CompareString(ref_unit, "kg/hr", TextCompare: false) == 0) | (Operators.CompareString(ref_unit, "kg/sec", TextCompare: false) == 0) | (Operators.CompareString(ref_unit, "kg/h", TextCompare: false) == 0)))
							{
								goto IL_0416;
							}
							goto IL_042c;
							IL_0416:
							num = 72;
							goto IL_041a;
							IL_041a:
							num = 73;
							num14 *= 16.01848396;
							goto IL_042c;
							IL_042c:
							num = 75;
							switch (num5)
							{
							case 1:
							case 3:
							case 5:
							case 7:
							case 9:
							case 11:
							case 13:
							case 15:
								break;
							default:
								goto IL_0499;
							}
							goto IL_0476;
							IL_0499:
							num = 82;
							fluidDatas[num12].get_Alignment(CSection.eAlignment.eaBottom).RhoG.SI = num14;
							goto IL_1004;
							IL_0476:
							num = 79;
							fluidDatas[num12].get_Alignment(CSection.eAlignment.eaTop).RhoG.SI = num14;
							goto IL_1004;
							IL_1004:
							num = 273;
							num8 = (short)unchecked(num8 + 1);
							if (num8 <= 8)
							{
								goto IL_0329;
							}
							goto IL_101a;
							IL_101a:
							num = 275;
							num5 = (short)unchecked(num5 + 1);
							if (num5 <= 16)
							{
								goto IL_0125;
							}
							goto IL_102e;
							IL_102e:
							num = 276;
							num15 = 1;
							goto IL_1038;
							IL_1038:
							num = 277;
							num16 = (short)Math.Round(Conversion.Int((double)num5 / 2.0));
							num8 = 1;
							goto IL_10f9;
							IL_10f9:
							if (num8 <= num16)
							{
								goto IL_1060;
							}
							goto IL_1102;
							IL_1102:
							num = 284;
							Grid1.PopCurrentCell();
							break;
							IL_1060:
							num = 278;
							if (geometryData[num8] == null)
							{
								goto IL_1072;
							}
							goto IL_1087;
							IL_1072:
							num = 279;
							geometryData[num8] = new CPackingGeometry();
							goto IL_1087;
							IL_1087:
							num = 281;
							geometryData[num8].NTSReq.SI = Conversion.Val(stufe[(short)(num15 + 1)].Text) - Conversion.Val(stufe[num15].Text) + 1.0;
							goto IL_10dd;
							IL_10dd:
							num = 282;
							num15 = (short)(num15 + 2);
							goto IL_10eb;
							IL_10eb:
							num = 283;
							num8 = (short)unchecked(num8 + 1);
							goto IL_10f9;
							IL_004a:
							num = 6;
							fluidDatas[num5] = null;
							goto IL_0056;
							end_IL_0000_2:
							break;
						}
						num = 285;
						Grid1.ResumeLayout();
						break;
					}
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 5618;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private void ReadPro2File()
		{
			int try0000_dispatch = -1;
			int num = default(int);
			string prompt = default(string);
			int num2 = default(int);
			int num3 = default(int);
			short num5 = default(short);
			string prompt2 = default(string);
			string prompt3 = default(string);
			double num6 = default(double);
			double num7 = default(double);
			short num9 = default(short);
			short num10 = default(short);
			short num11 = default(short);
			short num12 = default(short);
			string text = default(string);
			string text2 = default(string);
			string @string = default(string);
			string str = default(string);
			string str2 = default(string);
			string str3 = default(string);
			string str4 = default(string);
			string str5 = default(string);
			string str6 = default(string);
			string str7 = default(string);
			string str8 = default(string);
			string text3 = default(string);
			string text4 = default(string);
			string text5 = default(string);
			string text6 = default(string);
			string text7 = default(string);
			string text8 = default(string);
			string str9 = default(string);
			string str10 = default(string);
			string str11 = default(string);
			string str12 = default(string);
			string text9 = default(string);
			string text10 = default(string);
			string text11 = default(string);
			string text12 = default(string);
			string text13 = default(string);
			string text14 = default(string);
			short num13 = default(short);
			string text15 = default(string);
			string text16 = default(string);
			short num14 = default(short);
			string newKey = default(string);
			object obj = default(object);
			short num15 = default(short);
			short num16 = default(short);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					checked
					{
						short num8;
						switch (try0000_dispatch)
						{
						default:
							num = 1;
							prompt = "Input Error (Check stage number) !!";
							goto IL_000a;
						case 7894:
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
									int num4 = unchecked(num2 + 1);
									num2 = 0;
									switch (num4)
									{
									case 1:
										break;
									case 2:
										goto IL_000a;
									case 3:
										goto IL_0014;
									case 4:
										goto IL_001e;
									case 5:
										goto IL_002c;
									case 6:
										goto IL_003a;
									case 7:
										goto IL_0045;
									case 8:
									case 9:
										goto IL_0053;
									case 10:
										goto IL_005f;
									case 11:
									case 12:
										goto IL_006e;
									case 13:
										goto IL_0084;
									case 14:
									case 15:
										goto IL_0093;
									case 16:
										goto IL_00a9;
									case 17:
									case 18:
										goto IL_00b8;
									case 19:
										goto IL_00c7;
									case 20:
										goto IL_00d6;
									case 21:
										goto IL_00fc;
									case 22:
										goto IL_010a;
									case 23:
										goto IL_011b;
									case 24:
										goto IL_0122;
									case 25:
										goto IL_0129;
									case 26:
										goto IL_013a;
									case 27:
										goto IL_014b;
									case 28:
										goto IL_015f;
									case 29:
										goto IL_0170;
									case 30:
										goto IL_0180;
									case 31:
										goto IL_0187;
									case 32:
										goto IL_01a8;
									case 33:
									case 34:
										goto IL_01c3;
									case 35:
										goto IL_01d4;
									case 36:
										goto IL_01db;
									case 37:
										goto IL_0202;
									case 38:
										goto IL_0214;
									case 39:
										goto IL_0230;
									case 40:
										goto IL_0238;
									case 42:
									case 43:
										goto IL_0258;
									case 44:
										goto IL_027c;
									case 45:
										goto IL_028a;
									case 47:
									case 48:
										goto IL_02aa;
									case 49:
										goto IL_02e7;
									case 50:
										goto IL_02f5;
									case 52:
									case 53:
										goto IL_0315;
									case 54:
										goto IL_0352;
									case 55:
										goto IL_0360;
									case 57:
									case 58:
										goto IL_0380;
									case 59:
										goto IL_0389;
									case 61:
										goto IL_0391;
									case 62:
										goto IL_0395;
									case 60:
									case 63:
									case 64:
										goto IL_03bf;
									case 65:
										goto IL_03d1;
									case 66:
										goto IL_03e1;
									case 67:
										goto IL_03ef;
									case 70:
										goto IL_0411;
									case 69:
									case 71:
									case 72:
										goto IL_0415;
									case 73:
										goto IL_0428;
									case 74:
										goto IL_043b;
									case 75:
										goto IL_0446;
									case 76:
										goto IL_045d;
									case 77:
										goto IL_046a;
									case 78:
										goto IL_0489;
									case 79:
										goto IL_0496;
									case 80:
										goto IL_04ad;
									case 81:
										goto IL_04ba;
									case 82:
										goto IL_04d9;
									case 83:
										goto IL_04e6;
									case 84:
										goto IL_04fd;
									case 85:
										goto IL_050a;
									case 86:
										goto IL_0529;
									case 87:
										goto IL_0536;
									case 88:
										goto IL_054d;
									case 89:
										goto IL_055a;
									case 90:
										goto IL_0579;
									case 91:
										goto IL_0586;
									case 92:
										goto IL_059c;
									case 93:
										goto IL_05a7;
									case 94:
										goto IL_05c6;
									case 95:
										goto IL_05d3;
									case 96:
										goto IL_05e9;
									case 97:
										goto IL_05f4;
									case 98:
										goto IL_0613;
									case 99:
										goto IL_0620;
									case 100:
										goto IL_0637;
									case 101:
										goto IL_0644;
									case 102:
										goto IL_0663;
									case 103:
										goto IL_0670;
									case 104:
										goto IL_0687;
									case 105:
										goto IL_0694;
									case 106:
										goto IL_06b3;
									case 107:
										goto IL_06c0;
									case 108:
										goto IL_06d7;
									case 109:
										goto IL_06e4;
									case 110:
										goto IL_0703;
									case 111:
										goto IL_0710;
									case 112:
										goto IL_0727;
									case 113:
										goto IL_0734;
									case 114:
										goto IL_0753;
									case 115:
										goto IL_0760;
									case 116:
										goto IL_0777;
									case 117:
										goto IL_0784;
									case 118:
										goto IL_07a3;
									case 119:
										goto IL_07b0;
									case 120:
										goto IL_07c7;
									case 121:
										goto IL_07d4;
									case 122:
										goto IL_07f3;
									case 123:
										goto IL_0800;
									case 124:
										goto IL_0817;
									case 125:
										goto IL_0824;
									case 126:
										goto IL_0843;
									case 127:
										goto IL_0850;
									case 128:
										goto IL_0867;
									case 129:
										goto IL_0877;
									case 130:
										goto IL_0899;
									case 131:
										goto IL_08a9;
									case 132:
										goto IL_08c3;
									case 133:
										goto IL_08d3;
									case 134:
										goto IL_08f5;
									case 135:
										goto IL_0905;
									case 136:
										goto IL_091f;
									case 137:
										goto IL_092f;
									case 138:
										goto IL_0951;
									case 139:
										goto IL_0961;
									case 140:
										goto IL_097b;
									case 141:
										goto IL_098b;
									case 142:
										goto IL_09ad;
									case 143:
										goto IL_09bd;
									case 144:
										goto IL_09d7;
									case 145:
										goto IL_09e7;
									case 146:
										goto IL_0a09;
									case 147:
										goto IL_0a19;
									case 148:
										goto IL_0a33;
									case 149:
										goto IL_0a43;
									case 150:
										goto IL_0a65;
									case 151:
										goto IL_0a75;
									case 152:
										goto IL_0a8f;
									case 153:
										goto IL_0a9f;
									case 154:
										goto IL_0ac1;
									case 155:
										goto IL_0ad1;
									case 156:
										goto IL_0aeb;
									case 157:
										goto IL_0afb;
									case 158:
										goto IL_0b1d;
									case 159:
										goto IL_0b2d;
									case 160:
										goto IL_0b47;
									case 161:
										goto IL_0b57;
									case 162:
										goto IL_0b79;
									case 163:
										goto IL_0b89;
									case 164:
										goto IL_0ba3;
									case 165:
										goto IL_0bb3;
									case 166:
										goto IL_0bd5;
									case 167:
										goto IL_0be5;
									case 168:
										goto IL_0bff;
									case 169:
										goto IL_0c0f;
									case 170:
										goto IL_0c31;
									case 171:
										goto IL_0c41;
									case 172:
										goto IL_0c51;
									case 173:
										goto IL_0c61;
									case 174:
										goto IL_0c75;
									case 175:
										goto IL_0c81;
									case 177:
										goto IL_0c9d;
									case 178:
										goto IL_0ca4;
									case 176:
									case 179:
									case 180:
										goto IL_0caf;
									case 181:
										goto IL_0cc3;
									case 182:
										goto IL_0ccf;
									case 184:
										goto IL_0ceb;
									case 185:
										goto IL_0cf2;
									case 183:
									case 186:
									case 187:
										goto IL_0cfd;
									case 188:
										goto IL_0d0d;
									case 189:
										goto IL_0d1d;
									case 190:
										goto IL_0d2b;
									case 191:
										goto IL_0d4c;
									case 192:
										goto IL_0d5e;
									case 193:
										goto IL_0d73;
									case 194:
										goto IL_0d8b;
									case 195:
									case 196:
										goto IL_0da5;
									case 197:
										goto IL_0db3;
									case 199:
										goto IL_0dc0;
									case 200:
										goto IL_0dc7;
									case 198:
									case 201:
									case 202:
										goto IL_0dd2;
									case 203:
										goto IL_0de7;
									case 204:
										goto IL_0dfa;
									case 205:
										goto IL_0e0e;
									case 206:
										goto IL_0e27;
									case 207:
										goto IL_0e48;
									case 208:
									case 209:
										goto IL_0e66;
									case 211:
									case 213:
										goto IL_0eb4;
									case 215:
									case 216:
										goto IL_0edd;
									case 210:
									case 214:
									case 217:
									case 218:
										goto IL_0f04;
									case 219:
										goto IL_0f12;
									case 221:
										goto IL_0f1f;
									case 222:
										goto IL_0f26;
									case 220:
									case 223:
									case 224:
										goto IL_0f31;
									case 225:
										goto IL_0f53;
									case 226:
										goto IL_0f66;
									case 227:
										goto IL_0f7a;
									case 228:
										goto IL_0fa2;
									case 229:
										goto IL_0fc3;
									case 230:
									case 231:
										goto IL_0fe1;
									case 233:
									case 235:
										goto IL_102f;
									case 237:
									case 238:
										goto IL_1058;
									case 232:
									case 236:
									case 239:
									case 240:
										goto IL_107f;
									case 241:
										goto IL_108d;
									case 243:
										goto IL_109a;
									case 244:
										goto IL_10a1;
									case 242:
									case 245:
									case 246:
										goto IL_10ac;
									case 247:
										goto IL_10ce;
									case 248:
										goto IL_10e1;
									case 249:
										goto IL_10f5;
									case 250:
										goto IL_111d;
									case 251:
										goto IL_113e;
									case 252:
									case 253:
										goto IL_115c;
									case 255:
									case 257:
										goto IL_11aa;
									case 259:
									case 260:
										goto IL_11d3;
									case 254:
									case 258:
									case 261:
									case 262:
										goto IL_11fa;
									case 263:
										goto IL_1208;
									case 265:
										goto IL_1215;
									case 266:
										goto IL_121c;
									case 264:
									case 267:
									case 268:
										goto IL_1227;
									case 269:
										goto IL_123c;
									case 270:
										goto IL_124f;
									case 271:
										goto IL_1263;
									case 272:
										goto IL_127c;
									case 273:
										goto IL_129d;
									case 274:
									case 275:
										goto IL_12bb;
									case 277:
									case 279:
										goto IL_1309;
									case 281:
									case 282:
										goto IL_1332;
									case 276:
									case 280:
									case 283:
									case 284:
										goto IL_1359;
									case 285:
										goto IL_1367;
									case 287:
										goto IL_1374;
									case 288:
										goto IL_137b;
									case 286:
									case 289:
									case 290:
										goto IL_1386;
									case 291:
										goto IL_139b;
									case 292:
										goto IL_13ae;
									case 293:
										goto IL_13c2;
									case 294:
										goto IL_13db;
									case 296:
									case 298:
										goto IL_1429;
									case 300:
									case 301:
										goto IL_1452;
									case 295:
									case 299:
									case 302:
									case 303:
										goto IL_1479;
									case 304:
										goto IL_148c;
									case 305:
										goto IL_149f;
									case 306:
										goto IL_14c2;
									case 308:
									case 310:
										goto IL_1510;
									case 312:
									case 313:
										goto IL_1548;
									case 307:
									case 311:
									case 314:
									case 315:
									case 316:
										goto IL_157e;
									case 317:
										goto IL_158c;
									case 319:
										goto IL_1599;
									case 320:
										goto IL_15a0;
									case 318:
									case 321:
									case 322:
										goto IL_15ab;
									case 323:
										goto IL_15c0;
									case 324:
										goto IL_15d3;
									case 325:
										goto IL_15e7;
									case 326:
										goto IL_1600;
									case 328:
									case 330:
										goto IL_164e;
									case 332:
									case 333:
										goto IL_1677;
									case 327:
									case 331:
									case 334:
									case 335:
										goto IL_169e;
									case 336:
										goto IL_16ac;
									case 338:
										goto IL_16b9;
									case 339:
										goto IL_16c0;
									case 337:
									case 340:
									case 341:
										goto IL_16cb;
									case 342:
										goto IL_16e0;
									case 343:
										goto IL_16f3;
									case 344:
										goto IL_1707;
									case 345:
										goto IL_1720;
									case 347:
									case 349:
										goto IL_176e;
									case 351:
									case 352:
										goto IL_1797;
									case 346:
									case 350:
									case 353:
									case 354:
										goto IL_17be;
									case 41:
									case 46:
									case 51:
									case 56:
									case 68:
									case 355:
										goto IL_17d5;
									case 356:
										goto IL_17df;
									case 357:
										goto IL_1808;
									case 358:
										goto IL_181a;
									case 359:
									case 360:
										goto IL_182f;
									case 361:
										goto IL_1885;
									case 362:
										goto IL_1893;
									case 363:
										goto IL_18aa;
									case 364:
										goto end_IL_0000_2;
									case 366:
										num = 366;
										modErrorHandling.ErrorHandler("frmImport_ReadPro2File");
										goto case 367;
									case 367:
										num = 367;
										ProjectData.ClearProjectError();
										if (num2 != 0)
										{
											continue;
										}
										throw ProjectData.CreateProjectError(-2146828268);
									default:
										goto end_IL_0000;
									case 365:
									case 368:
										goto end_IL_0000_3;
									}
									break;
								}
								goto default;
							}
							IL_010a:
							num = 22;
							num5 = (short)unchecked(num5 + 1);
							goto IL_0115;
							IL_000a:
							num = 2;
							prompt2 = "Error (Maybe a Reboiler or Condenser is present)";
							goto IL_0014;
							IL_0014:
							num = 3;
							prompt3 = "Error (Please check stage !)";
							goto IL_001e;
							IL_001e:
							num = 4;
							num6 = 1000.0;
							goto IL_002c;
							IL_002c:
							num = 5;
							num7 = 1000.0;
							goto IL_003a;
							IL_003a:
							num = 6;
							if (faktor1)
							{
								goto IL_0045;
							}
							goto IL_0053;
							IL_0045:
							num = 7;
							num6 = 1.0;
							goto IL_0053;
							IL_0053:
							num = 9;
							if (faktor2)
							{
								goto IL_005f;
							}
							goto IL_006e;
							IL_005f:
							num = 10;
							num7 = 1.0;
							goto IL_006e;
							IL_006e:
							num = 12;
							if (!faktor1 & faktor4)
							{
								goto IL_0084;
							}
							goto IL_0093;
							IL_0084:
							num = 13;
							num6 = 1000000.0;
							goto IL_0093;
							IL_0093:
							num = 15;
							if (!faktor2 & faktor6)
							{
								goto IL_00a9;
							}
							goto IL_00b8;
							IL_00a9:
							num = 16;
							num7 = 1000000.0;
							goto IL_00b8;
							IL_00b8:
							num = 18;
							Grid1.SuspendLayout();
							goto IL_00c7;
							IL_00c7:
							num = 19;
							Grid1.PushCurrentCell();
							goto IL_00d6;
							IL_00d6:
							num = 20;
							num8 = (short)(Information.LBound(fluidDatas) + 1);
							num9 = (short)Information.UBound(fluidDatas);
							num5 = num8;
							goto IL_0115;
							IL_0115:
							if (num5 <= num9)
							{
								goto IL_00fc;
							}
							goto IL_011b;
							IL_011b:
							num = 23;
							num5 = 1;
							goto IL_0122;
							IL_0122:
							num = 24;
							num10 = 1;
							goto IL_0129;
							IL_0129:
							num = 25;
							Grid1.WrapperCol = num5;
							goto IL_013a;
							IL_013a:
							num = 26;
							Grid1.WrapperRow = num10;
							goto IL_014b;
							IL_014b:
							num = 27;
							Grid1.Text = string.Empty;
							goto IL_015f;
							IL_015f:
							num = 28;
							num10 = (short)unchecked(num10 + 1);
							if (num10 <= 16)
							{
								goto IL_0129;
							}
							goto IL_0170;
							IL_0170:
							num = 29;
							num5 = (short)unchecked(num5 + 1);
							if (num5 <= 7)
							{
								goto IL_0122;
							}
							goto IL_0180;
							IL_0180:
							num = 30;
							num5 = 2;
							goto IL_0187;
							IL_0187:
							num = 31;
							if (Strings.Len(stufe[(short)(num5 - 1)].Text) == 0)
							{
								goto IL_01a8;
							}
							goto IL_01c3;
							IL_01a8:
							num = 32;
							stufe[num5].Text = string.Empty;
							goto IL_01c3;
							IL_01c3:
							num = 34;
							num5 = (short)unchecked(num5 + 1);
							if (num5 <= 16)
							{
								goto IL_0187;
							}
							goto IL_01d4;
							IL_01d4:
							num = 35;
							num5 = 1;
							goto IL_01db;
							IL_01db:
							num = 36;
							num11 = (short)Math.Round(mdlSupport.CNum(Strings.Trim(stufe[num5].Text)));
							goto IL_0202;
							IL_0202:
							num = 37;
							num11 = (short)Math.Round(Conversion.Int((double)num11));
							goto IL_0214;
							IL_0214:
							num = 38;
							stufe[num5].Text = Conversions.ToString(unchecked((int)num11));
							goto IL_0230;
							IL_0230:
							num = 39;
							if (num11 == 0)
							{
								goto IL_0238;
							}
							goto IL_0258;
							IL_0238:
							num = 40;
							stufe[num5].Text = string.Empty;
							goto IL_17d5;
							IL_0258:
							num = 43;
							if ((num11 < 0) | ((double)num11 > mdlSupport.CNum(Strings.Trim(totts.Text))))
							{
								goto IL_027c;
							}
							goto IL_02aa;
							IL_027c:
							num = 44;
							Interaction.MsgBox(prompt);
							goto IL_028a;
							IL_028a:
							num = 45;
							stufe[num5].Text = "??";
							goto IL_17d5;
							IL_02aa:
							num = 48;
							if ((Strings.InStr(Strings.UCase(vft[num11]), "BOILER") > 1) | (Strings.InStr(Strings.UCase(vft[num11]), "ENSE") > 1))
							{
								goto IL_02e7;
							}
							goto IL_0315;
							IL_02e7:
							num = 49;
							Interaction.MsgBox(prompt2);
							goto IL_02f5;
							IL_02f5:
							num = 50;
							stufe[num5].Text = "??";
							goto IL_17d5;
							IL_0315:
							num = 53;
							if ((Strings.InStr(Strings.UCase(vtt[num11]), "BOILER") > 1) | (Strings.InStr(Strings.UCase(vtt[num11]), "ENSE") > 1))
							{
								goto IL_0352;
							}
							goto IL_0380;
							IL_0352:
							num = 54;
							Interaction.MsgBox(prompt2);
							goto IL_0360;
							IL_0360:
							num = 55;
							stufe[num5].Text = "??";
							goto IL_17d5;
							IL_0380:
							num = 58;
							if (num5 == 1)
							{
								goto IL_0389;
							}
							goto IL_0391;
							IL_0389:
							num = 59;
							num12 = 1;
							goto IL_03bf;
							IL_0391:
							num = 61;
							goto IL_0395;
							IL_0395:
							num = 62;
							num12 = (short)Math.Round(mdlSupport.CNum(Strings.Trim(stufe[(short)(num5 - 1)].Text)));
							goto IL_03bf;
							IL_03bf:
							num = 64;
							num12 = (short)Math.Round(Conversion.Int((double)num12));
							goto IL_03d1;
							IL_03d1:
							num = 65;
							if (unchecked(num5 > 1 && num12 > num11))
							{
								goto IL_03e1;
							}
							goto IL_0411;
							IL_03e1:
							num = 66;
							Interaction.MsgBox(prompt3);
							goto IL_03ef;
							IL_03ef:
							num = 67;
							stufe[num5].Text = "??";
							goto IL_17d5;
							IL_0411:
							num = 70;
							goto IL_0415;
							IL_0415:
							num = 72;
							text = Strings.Trim(vtt[num11]);
							goto IL_0428;
							IL_0428:
							num = 73;
							text2 = Strings.Trim(vft[num11]);
							goto IL_043b;
							IL_043b:
							num = 74;
							@string = " ";
							goto IL_0446;
							IL_0446:
							num = 75;
							str = Strings.Left(text, Strings.InStr(text, @string));
							goto IL_045d;
							IL_045d:
							num = 76;
							str = Strings.Trim(str);
							goto IL_046a;
							IL_046a:
							num = 77;
							text = Strings.Right(text, Strings.Len(text) - Strings.InStr(text, @string));
							goto IL_0489;
							IL_0489:
							num = 78;
							text = Strings.Trim(text);
							goto IL_0496;
							IL_0496:
							num = 79;
							str2 = Strings.Left(text2, Strings.InStr(text2, @string));
							goto IL_04ad;
							IL_04ad:
							num = 80;
							str2 = Strings.Trim(str2);
							goto IL_04ba;
							IL_04ba:
							num = 81;
							text2 = Strings.Right(text2, Strings.Len(text2) - Strings.InStr(text2, @string));
							goto IL_04d9;
							IL_04d9:
							num = 82;
							text2 = Strings.Trim(text2);
							goto IL_04e6;
							IL_04e6:
							num = 83;
							str3 = Strings.Left(text, Strings.InStr(text, @string));
							goto IL_04fd;
							IL_04fd:
							num = 84;
							str3 = Strings.Trim(str3);
							goto IL_050a;
							IL_050a:
							num = 85;
							text = Strings.Right(text, Strings.Len(text) - Strings.InStr(text, @string));
							goto IL_0529;
							IL_0529:
							num = 86;
							text = Strings.Trim(text);
							goto IL_0536;
							IL_0536:
							num = 87;
							str4 = Strings.Left(text2, Strings.InStr(text2, @string));
							goto IL_054d;
							IL_054d:
							num = 88;
							str4 = Strings.Trim(str4);
							goto IL_055a;
							IL_055a:
							num = 89;
							text2 = Strings.Right(text2, Strings.Len(text2) - Strings.InStr(text2, @string));
							goto IL_0579;
							IL_0579:
							num = 90;
							text2 = Strings.Trim(text2);
							goto IL_0586;
							IL_0586:
							num = 91;
							str5 = Strings.Left(text, Strings.InStr(text, @string));
							goto IL_059c;
							IL_059c:
							num = 92;
							str5 = Strings.Trim(str5);
							goto IL_05a7;
							IL_05a7:
							num = 93;
							text = Strings.Right(text, Strings.Len(text) - Strings.InStr(text, @string));
							goto IL_05c6;
							IL_05c6:
							num = 94;
							text = Strings.Trim(text);
							goto IL_05d3;
							IL_05d3:
							num = 95;
							str6 = Strings.Left(text2, Strings.InStr(text2, @string));
							goto IL_05e9;
							IL_05e9:
							num = 96;
							str6 = Strings.Trim(str6);
							goto IL_05f4;
							IL_05f4:
							num = 97;
							text2 = Strings.Right(text2, Strings.Len(text2) - Strings.InStr(text2, @string));
							goto IL_0613;
							IL_0613:
							num = 98;
							text2 = Strings.Trim(text2);
							goto IL_0620;
							IL_0620:
							num = 99;
							str7 = Strings.Left(text, Strings.InStr(text, @string));
							goto IL_0637;
							IL_0637:
							num = 100;
							str7 = Strings.Trim(str7);
							goto IL_0644;
							IL_0644:
							num = 101;
							text = Strings.Right(text, Strings.Len(text) - Strings.InStr(text, @string));
							goto IL_0663;
							IL_0663:
							num = 102;
							text = Strings.Trim(text);
							goto IL_0670;
							IL_0670:
							num = 103;
							str8 = Strings.Left(text2, Strings.InStr(text2, @string));
							goto IL_0687;
							IL_0687:
							num = 104;
							str8 = Strings.Trim(str8);
							goto IL_0694;
							IL_0694:
							num = 105;
							text2 = Strings.Right(text2, Strings.Len(text2) - Strings.InStr(text2, @string));
							goto IL_06b3;
							IL_06b3:
							num = 106;
							text2 = Strings.Trim(text2);
							goto IL_06c0;
							IL_06c0:
							num = 107;
							text3 = Strings.Left(text, Strings.InStr(text, @string));
							goto IL_06d7;
							IL_06d7:
							num = 108;
							text3 = Strings.Trim(text3);
							goto IL_06e4;
							IL_06e4:
							num = 109;
							text = Strings.Right(text, Strings.Len(text) - Strings.InStr(text, @string));
							goto IL_0703;
							IL_0703:
							num = 110;
							text = Strings.Trim(text);
							goto IL_0710;
							IL_0710:
							num = 111;
							text4 = Strings.Left(text2, Strings.InStr(text2, @string));
							goto IL_0727;
							IL_0727:
							num = 112;
							text4 = Strings.Trim(text4);
							goto IL_0734;
							IL_0734:
							num = 113;
							text2 = Strings.Right(text2, Strings.Len(text2) - Strings.InStr(text2, @string));
							goto IL_0753;
							IL_0753:
							num = 114;
							text2 = Strings.Trim(text2);
							goto IL_0760;
							IL_0760:
							num = 115;
							text5 = Strings.Left(text, Strings.InStr(text, @string));
							goto IL_0777;
							IL_0777:
							num = 116;
							text5 = Strings.Trim(text5);
							goto IL_0784;
							IL_0784:
							num = 117;
							text = Strings.Right(text, Strings.Len(text) - Strings.InStr(text, @string));
							goto IL_07a3;
							IL_07a3:
							num = 118;
							text = Strings.Trim(text);
							goto IL_07b0;
							IL_07b0:
							num = 119;
							text6 = Strings.Left(text2, Strings.InStr(text2, @string));
							goto IL_07c7;
							IL_07c7:
							num = 120;
							text6 = Strings.Trim(text6);
							goto IL_07d4;
							IL_07d4:
							num = 121;
							text2 = Strings.Right(text2, Strings.Len(text2) - Strings.InStr(text2, @string));
							goto IL_07f3;
							IL_07f3:
							num = 122;
							text2 = Strings.Trim(text2);
							goto IL_0800;
							IL_0800:
							num = 123;
							text7 = Strings.Left(text, Strings.InStr(text, @string));
							goto IL_0817;
							IL_0817:
							num = 124;
							text7 = Strings.Trim(text7);
							goto IL_0824;
							IL_0824:
							num = 125;
							text = Strings.Right(text, Strings.Len(text) - Strings.InStr(text, @string));
							goto IL_0843;
							IL_0843:
							num = 126;
							text = Strings.Trim(text);
							goto IL_0850;
							IL_0850:
							num = 127;
							text8 = Strings.Left(text2, Strings.InStr(text2, @string));
							goto IL_0867;
							IL_0867:
							num = 128;
							text8 = Strings.Trim(text8);
							goto IL_0877;
							IL_0877:
							num = 129;
							text2 = Strings.Right(text2, Strings.Len(text2) - Strings.InStr(text2, @string));
							goto IL_0899;
							IL_0899:
							num = 130;
							text2 = Strings.Trim(text2);
							goto IL_08a9;
							IL_08a9:
							num = 131;
							str9 = Strings.Left(text, Strings.InStr(text, @string));
							goto IL_08c3;
							IL_08c3:
							num = 132;
							str9 = Strings.Trim(str9);
							goto IL_08d3;
							IL_08d3:
							num = 133;
							text = Strings.Right(text, Strings.Len(text) - Strings.InStr(text, @string));
							goto IL_08f5;
							IL_08f5:
							num = 134;
							text = Strings.Trim(text);
							goto IL_0905;
							IL_0905:
							num = 135;
							str10 = Strings.Left(text2, Strings.InStr(text2, @string));
							goto IL_091f;
							IL_091f:
							num = 136;
							str10 = Strings.Trim(str10);
							goto IL_092f;
							IL_092f:
							num = 137;
							text2 = Strings.Right(text2, Strings.Len(text2) - Strings.InStr(text2, @string));
							goto IL_0951;
							IL_0951:
							num = 138;
							text2 = Strings.Trim(text2);
							goto IL_0961;
							IL_0961:
							num = 139;
							str11 = Strings.Left(text, Strings.InStr(text, @string));
							goto IL_097b;
							IL_097b:
							num = 140;
							str11 = Strings.Trim(str11);
							goto IL_098b;
							IL_098b:
							num = 141;
							text = Strings.Right(text, Strings.Len(text) - Strings.InStr(text, @string));
							goto IL_09ad;
							IL_09ad:
							num = 142;
							text = Strings.Trim(text);
							goto IL_09bd;
							IL_09bd:
							num = 143;
							str12 = Strings.Left(text2, Strings.InStr(text2, @string));
							goto IL_09d7;
							IL_09d7:
							num = 144;
							str12 = Strings.Trim(str12);
							goto IL_09e7;
							IL_09e7:
							num = 145;
							text2 = Strings.Right(text2, Strings.Len(text2) - Strings.InStr(text2, @string));
							goto IL_0a09;
							IL_0a09:
							num = 146;
							text2 = Strings.Trim(text2);
							goto IL_0a19;
							IL_0a19:
							num = 147;
							text9 = Strings.Left(text, Strings.InStr(text, @string));
							goto IL_0a33;
							IL_0a33:
							num = 148;
							text9 = Strings.Trim(text9);
							goto IL_0a43;
							IL_0a43:
							num = 149;
							text = Strings.Right(text, Strings.Len(text) - Strings.InStr(text, @string));
							goto IL_0a65;
							IL_0a65:
							num = 150;
							text = Strings.Trim(text);
							goto IL_0a75;
							IL_0a75:
							num = 151;
							text10 = Strings.Left(text2, Strings.InStr(text2, @string));
							goto IL_0a8f;
							IL_0a8f:
							num = 152;
							text10 = Strings.Trim(text10);
							goto IL_0a9f;
							IL_0a9f:
							num = 153;
							text2 = Strings.Right(text2, Strings.Len(text2) - Strings.InStr(text2, @string));
							goto IL_0ac1;
							IL_0ac1:
							num = 154;
							text2 = Strings.Trim(text2);
							goto IL_0ad1;
							IL_0ad1:
							num = 155;
							text11 = Strings.Left(text, Strings.InStr(text, @string));
							goto IL_0aeb;
							IL_0aeb:
							num = 156;
							text11 = Strings.Trim(text11);
							goto IL_0afb;
							IL_0afb:
							num = 157;
							text = Strings.Right(text, Strings.Len(text) - Strings.InStr(text, @string));
							goto IL_0b1d;
							IL_0b1d:
							num = 158;
							text = Strings.Trim(text);
							goto IL_0b2d;
							IL_0b2d:
							num = 159;
							text12 = Strings.Left(text2, Strings.InStr(text2, @string));
							goto IL_0b47;
							IL_0b47:
							num = 160;
							text12 = Strings.Trim(text12);
							goto IL_0b57;
							IL_0b57:
							num = 161;
							text2 = Strings.Right(text2, Strings.Len(text2) - Strings.InStr(text2, @string));
							goto IL_0b79;
							IL_0b79:
							num = 162;
							text2 = Strings.Trim(text2);
							goto IL_0b89;
							IL_0b89:
							num = 163;
							text13 = Strings.Left(text, Strings.InStr(text, @string));
							goto IL_0ba3;
							IL_0ba3:
							num = 164;
							text13 = Strings.Trim(text13);
							goto IL_0bb3;
							IL_0bb3:
							num = 165;
							text = Strings.Right(text, Strings.Len(text) - Strings.InStr(text, @string));
							goto IL_0bd5;
							IL_0bd5:
							num = 166;
							text = Strings.Trim(text);
							goto IL_0be5;
							IL_0be5:
							num = 167;
							text14 = Strings.Left(text2, Strings.InStr(text2, @string));
							goto IL_0bff;
							IL_0bff:
							num = 168;
							text14 = Strings.Trim(text14);
							goto IL_0c0f;
							IL_0c0f:
							num = 169;
							text2 = Strings.Right(text2, Strings.Len(text2) - Strings.InStr(text2, @string));
							goto IL_0c31;
							IL_0c31:
							num = 170;
							text2 = Strings.Trim(text2);
							goto IL_0c41;
							IL_0c41:
							num = 171;
							text = Strings.Trim(text);
							goto IL_0c51;
							IL_0c51:
							num = 172;
							text2 = Strings.Trim(text2);
							goto IL_0c61;
							IL_0c61:
							num = 173;
							num13 = (short)Strings.InStr(text, @string);
							goto IL_0c75;
							IL_0c75:
							num = 174;
							if (num13 > 0)
							{
								goto IL_0c81;
							}
							goto IL_0c9d;
							IL_0c81:
							num = 175;
							text15 = Strings.Left(text, Strings.InStr(text, @string));
							goto IL_0caf;
							IL_0c9d:
							num = 177;
							goto IL_0ca4;
							IL_0ca4:
							num = 178;
							text15 = text;
							goto IL_0caf;
							IL_0caf:
							num = 180;
							num13 = (short)Strings.InStr(text2, @string);
							goto IL_0cc3;
							IL_0cc3:
							num = 181;
							if (num13 > 0)
							{
								goto IL_0ccf;
							}
							goto IL_0ceb;
							IL_0ccf:
							num = 182;
							text16 = Strings.Left(text2, Strings.InStr(text2, @string));
							goto IL_0cfd;
							IL_0ceb:
							num = 184;
							goto IL_0cf2;
							IL_0cf2:
							num = 185;
							text16 = text2;
							goto IL_0cfd;
							IL_0cfd:
							num = 187;
							text15 = Strings.Trim(text15);
							goto IL_0d0d;
							IL_0d0d:
							num = 188;
							text16 = Strings.Trim(text16);
							goto IL_0d1d;
							IL_0d1d:
							num = 189;
							num14 = (short)(num5 + 1);
							goto IL_0d2b;
							IL_0d2b:
							num = 190;
							num14 = (short)Math.Round(Conversion.Fix((double)num14 / 2.0));
							goto IL_0d4c;
							IL_0d4c:
							num = 191;
							if (fluidDatas[num14] == null)
							{
								goto IL_0d5e;
							}
							goto IL_0da5;
							IL_0d5e:
							num = 192;
							fluidDatas[num14] = new CFluidData();
							goto IL_0d73;
							IL_0d73:
							num = 193;
							newKey = CProject.KeyProvider.GetNewKey("Fluid");
							goto IL_0d8b;
							IL_0d8b:
							num = 194;
							fluidDatas[num14].Init(newKey, newKey, CSection.eSectionType.stPacking);
							goto IL_0da5;
							IL_0da5:
							num = 196;
							if (unchecked(num5 % 2) == 0)
							{
								goto IL_0db3;
							}
							goto IL_0dc0;
							IL_0db3:
							num = 197;
							obj = text5;
							goto IL_0dd2;
							IL_0dc0:
							num = 199;
							goto IL_0dc7;
							IL_0dc7:
							num = 200;
							obj = text6;
							goto IL_0dd2;
							IL_0dd2:
							num = 202;
							obj = Strings.Trim(Conversions.ToString(obj));
							goto IL_0de7;
							IL_0de7:
							num = 203;
							Grid1.WrapperCol = 1;
							goto IL_0dfa;
							IL_0dfa:
							num = 204;
							Grid1.WrapperRow = num5;
							goto IL_0e0e;
							IL_0e0e:
							num = 205;
							Grid1.Text = Conversions.ToString(obj);
							goto IL_0e27;
							IL_0e27:
							num = 206;
							if (Operators.CompareString(Strings.Left(text_unit, 7), "[KG/HR]", TextCompare: false) != 0)
							{
								goto IL_0e48;
							}
							goto IL_0e66;
							IL_0e48:
							num = 207;
							obj = Operators.MultiplyObject(obj, 16.01848396);
							goto IL_0e66;
							IL_0e66:
							num = 209;
							switch (num5)
							{
							case 1:
							case 3:
							case 5:
							case 7:
							case 9:
							case 11:
							case 13:
							case 15:
								break;
							default:
								goto IL_0edd;
							}
							goto IL_0eb4;
							IL_0edd:
							num = 216;
							fluidDatas[num14].get_Alignment(CSection.eAlignment.eaBottom).RhoG.SI = Conversions.ToDouble(obj);
							goto IL_0f04;
							IL_0eb4:
							num = 213;
							fluidDatas[num14].get_Alignment(CSection.eAlignment.eaTop).RhoG.SI = Conversions.ToDouble(obj);
							goto IL_0f04;
							IL_0f04:
							num = 218;
							if (unchecked(num5 % 2) == 0)
							{
								goto IL_0f12;
							}
							goto IL_0f1f;
							IL_0f12:
							num = 219;
							obj = text3;
							goto IL_0f31;
							IL_0f1f:
							num = 221;
							goto IL_0f26;
							IL_0f26:
							num = 222;
							obj = text4;
							goto IL_0f31;
							IL_0f31:
							num = 224;
							obj = mdlSupport.CNum(Strings.Trim(Conversions.ToString(obj))) * num6;
							goto IL_0f53;
							IL_0f53:
							num = 225;
							Grid1.WrapperCol = 2;
							goto IL_0f66;
							IL_0f66:
							num = 226;
							Grid1.WrapperRow = num5;
							goto IL_0f7a;
							IL_0f7a:
							num = 227;
							Grid1.Text = Strings.Format(Conversions.ToDouble(obj), "#########0.0");
							goto IL_0fa2;
							IL_0fa2:
							num = 228;
							if (Operators.CompareString(Strings.Left(text_unit, 7), "[KG/HR]", TextCompare: false) != 0)
							{
								goto IL_0fc3;
							}
							goto IL_0fe1;
							IL_0fc3:
							num = 229;
							obj = Operators.MultiplyObject(obj, 0.45359237);
							goto IL_0fe1;
							IL_0fe1:
							num = 231;
							switch (num5)
							{
							case 1:
							case 3:
							case 5:
							case 7:
							case 9:
							case 11:
							case 13:
							case 15:
								break;
							default:
								goto IL_1058;
							}
							goto IL_102f;
							IL_1058:
							num = 238;
							fluidDatas[num14].get_Alignment(CSection.eAlignment.eaBottom).FlowG.SI = Conversions.ToDouble(obj);
							goto IL_107f;
							IL_102f:
							num = 235;
							fluidDatas[num14].get_Alignment(CSection.eAlignment.eaTop).FlowG.SI = Conversions.ToDouble(obj);
							goto IL_107f;
							IL_107f:
							num = 240;
							if (unchecked(num5 % 2) == 0)
							{
								goto IL_108d;
							}
							goto IL_109a;
							IL_108d:
							num = 241;
							obj = text9;
							goto IL_10ac;
							IL_109a:
							num = 243;
							goto IL_10a1;
							IL_10a1:
							num = 244;
							obj = text10;
							goto IL_10ac;
							IL_10ac:
							num = 246;
							obj = mdlSupport.CNum(Strings.Trim(Conversions.ToString(obj))) * num7;
							goto IL_10ce;
							IL_10ce:
							num = 247;
							Grid1.WrapperCol = 4;
							goto IL_10e1;
							IL_10e1:
							num = 248;
							Grid1.WrapperRow = num5;
							goto IL_10f5;
							IL_10f5:
							num = 249;
							Grid1.Text = Strings.Format(Conversions.ToDouble(obj), "#########0.0");
							goto IL_111d;
							IL_111d:
							num = 250;
							if (Operators.CompareString(Strings.Left(text_unit, 7), "[KG/HR]", TextCompare: false) != 0)
							{
								goto IL_113e;
							}
							goto IL_115c;
							IL_113e:
							num = 251;
							obj = Operators.MultiplyObject(obj, 0.45359237);
							goto IL_115c;
							IL_115c:
							num = 253;
							switch (num5)
							{
							case 1:
							case 3:
							case 5:
							case 7:
							case 9:
							case 11:
							case 13:
							case 15:
								break;
							default:
								goto IL_11d3;
							}
							goto IL_11aa;
							IL_11d3:
							num = 260;
							fluidDatas[num14].get_Alignment(CSection.eAlignment.eaBottom).FlowL.SI = Conversions.ToDouble(obj);
							goto IL_11fa;
							IL_11aa:
							num = 257;
							fluidDatas[num14].get_Alignment(CSection.eAlignment.eaTop).FlowL.SI = Conversions.ToDouble(obj);
							goto IL_11fa;
							IL_11fa:
							num = 262;
							if (unchecked(num5 % 2) == 0)
							{
								goto IL_1208;
							}
							goto IL_1215;
							IL_1208:
							num = 263;
							obj = text11;
							goto IL_1227;
							IL_1215:
							num = 265;
							goto IL_121c;
							IL_121c:
							num = 266;
							obj = text12;
							goto IL_1227;
							IL_1227:
							num = 268;
							obj = Strings.Trim(Conversions.ToString(obj));
							goto IL_123c;
							IL_123c:
							num = 269;
							Grid1.WrapperCol = 3;
							goto IL_124f;
							IL_124f:
							num = 270;
							Grid1.WrapperRow = num5;
							goto IL_1263;
							IL_1263:
							num = 271;
							Grid1.Text = Conversions.ToString(obj);
							goto IL_127c;
							IL_127c:
							num = 272;
							if (Operators.CompareString(Strings.Left(text_unit, 7), "[KG/HR]", TextCompare: false) != 0)
							{
								goto IL_129d;
							}
							goto IL_12bb;
							IL_129d:
							num = 273;
							obj = Operators.MultiplyObject(obj, 16.01848396);
							goto IL_12bb;
							IL_12bb:
							num = 275;
							switch (num5)
							{
							case 1:
							case 3:
							case 5:
							case 7:
							case 9:
							case 11:
							case 13:
							case 15:
								break;
							default:
								goto IL_1332;
							}
							goto IL_1309;
							IL_1332:
							num = 282;
							fluidDatas[num14].get_Alignment(CSection.eAlignment.eaBottom).RhoL.SI = Conversions.ToDouble(obj);
							goto IL_1359;
							IL_1309:
							num = 279;
							fluidDatas[num14].get_Alignment(CSection.eAlignment.eaTop).RhoL.SI = Conversions.ToDouble(obj);
							goto IL_1359;
							IL_1359:
							num = 284;
							if (unchecked(num5 % 2) == 0)
							{
								goto IL_1367;
							}
							goto IL_1374;
							IL_1367:
							num = 285;
							obj = text15;
							goto IL_1386;
							IL_1374:
							num = 287;
							goto IL_137b;
							IL_137b:
							num = 288;
							obj = text16;
							goto IL_1386;
							IL_1386:
							num = 290;
							obj = Strings.Trim(Conversions.ToString(obj));
							goto IL_139b;
							IL_139b:
							num = 291;
							Grid1.WrapperCol = 7;
							goto IL_13ae;
							IL_13ae:
							num = 292;
							Grid1.WrapperRow = num5;
							goto IL_13c2;
							IL_13c2:
							num = 293;
							Grid1.Text = Conversions.ToString(obj);
							goto IL_13db;
							IL_13db:
							num = 294;
							switch (num5)
							{
							case 1:
							case 3:
							case 5:
							case 7:
							case 9:
							case 11:
							case 13:
							case 15:
								break;
							default:
								goto IL_1452;
							}
							goto IL_1429;
							IL_1452:
							num = 301;
							fluidDatas[num14].get_Alignment(CSection.eAlignment.eaBottom).Sigma.SI = Conversions.ToDouble(obj);
							goto IL_1479;
							IL_1429:
							num = 298;
							fluidDatas[num14].get_Alignment(CSection.eAlignment.eaTop).Sigma.SI = Conversions.ToDouble(obj);
							goto IL_1479;
							IL_1479:
							num = 303;
							Grid1.WrapperCol = 7;
							goto IL_148c;
							IL_148c:
							num = 304;
							Grid1.WrapperRow = 0;
							goto IL_149f;
							IL_149f:
							num = 305;
							if (Operators.CompareString(Grid1.Text, "[N/M]", TextCompare: false) == 0)
							{
								goto IL_14c2;
							}
							goto IL_157e;
							IL_14c2:
							num = 306;
							switch (num5)
							{
							case 1:
							case 3:
							case 5:
							case 7:
							case 9:
							case 11:
							case 13:
							case 15:
								break;
							default:
								goto IL_1548;
							}
							goto IL_1510;
							IL_1548:
							num = 313;
							fluidDatas[num14].get_Alignment(CSection.eAlignment.eaBottom).Sigma.SI = Conversions.ToDouble(Operators.MultiplyObject(1000, obj));
							goto IL_157e;
							IL_1510:
							num = 310;
							fluidDatas[num14].get_Alignment(CSection.eAlignment.eaTop).Sigma.SI = Conversions.ToDouble(Operators.MultiplyObject(1000, obj));
							goto IL_157e;
							IL_157e:
							num = 316;
							if (unchecked(num5 % 2) == 0)
							{
								goto IL_158c;
							}
							goto IL_1599;
							IL_158c:
							num = 317;
							obj = text13;
							goto IL_15ab;
							IL_1599:
							num = 319;
							goto IL_15a0;
							IL_15a0:
							num = 320;
							obj = text14;
							goto IL_15ab;
							IL_15ab:
							num = 322;
							obj = Strings.Trim(Conversions.ToString(obj));
							goto IL_15c0;
							IL_15c0:
							num = 323;
							Grid1.WrapperCol = 5;
							goto IL_15d3;
							IL_15d3:
							num = 324;
							Grid1.WrapperRow = num5;
							goto IL_15e7;
							IL_15e7:
							num = 325;
							Grid1.Text = Conversions.ToString(obj);
							goto IL_1600;
							IL_1600:
							num = 326;
							switch (num5)
							{
							case 1:
							case 3:
							case 5:
							case 7:
							case 9:
							case 11:
							case 13:
							case 15:
								break;
							default:
								goto IL_1677;
							}
							goto IL_164e;
							IL_1677:
							num = 333;
							fluidDatas[num14].get_Alignment(CSection.eAlignment.eaBottom).EtaL.SI = Conversions.ToDouble(obj);
							goto IL_169e;
							IL_164e:
							num = 330;
							fluidDatas[num14].get_Alignment(CSection.eAlignment.eaTop).EtaL.SI = Conversions.ToDouble(obj);
							goto IL_169e;
							IL_169e:
							num = 335;
							if (unchecked(num5 % 2) == 0)
							{
								goto IL_16ac;
							}
							goto IL_16b9;
							IL_16ac:
							num = 336;
							obj = text7;
							goto IL_16cb;
							IL_16b9:
							num = 338;
							goto IL_16c0;
							IL_16c0:
							num = 339;
							obj = text8;
							goto IL_16cb;
							IL_16cb:
							num = 341;
							obj = Strings.Trim(Conversions.ToString(obj));
							goto IL_16e0;
							IL_16e0:
							num = 342;
							Grid1.WrapperCol = 6;
							goto IL_16f3;
							IL_16f3:
							num = 343;
							Grid1.WrapperRow = num5;
							goto IL_1707;
							IL_1707:
							num = 344;
							Grid1.Text = Conversions.ToString(obj);
							goto IL_1720;
							IL_1720:
							num = 345;
							switch (num5)
							{
							case 1:
							case 3:
							case 5:
							case 7:
							case 9:
							case 11:
							case 13:
							case 15:
								break;
							default:
								goto IL_1797;
							}
							goto IL_176e;
							IL_1797:
							num = 352;
							fluidDatas[num14].get_Alignment(CSection.eAlignment.eaBottom).EtaG.SI = Conversions.ToDouble(obj);
							goto IL_17be;
							IL_176e:
							num = 349;
							fluidDatas[num14].get_Alignment(CSection.eAlignment.eaTop).EtaG.SI = Conversions.ToDouble(obj);
							goto IL_17be;
							IL_17be:
							num = 354;
							num5 = (short)unchecked(num5 + 1);
							if (num5 <= 16)
							{
								goto IL_01db;
							}
							goto IL_17d5;
							IL_17d5:
							num = 355;
							num15 = 1;
							goto IL_17df;
							IL_17df:
							num = 356;
							num16 = (short)Math.Round(Conversion.Int((double)num5 / 2.0));
							num10 = 1;
							goto IL_18a1;
							IL_18a1:
							if (num10 <= num16)
							{
								goto IL_1808;
							}
							goto IL_18aa;
							IL_18aa:
							num = 363;
							Grid1.PopCurrentCell();
							break;
							IL_1808:
							num = 357;
							if (geometryData[num10] == null)
							{
								goto IL_181a;
							}
							goto IL_182f;
							IL_181a:
							num = 358;
							geometryData[num10] = new CPackingGeometry();
							goto IL_182f;
							IL_182f:
							num = 360;
							geometryData[num10].NTSReq.SI = mdlSupport.CNum(stufe[(short)(num15 + 1)].Text) - mdlSupport.CNum(stufe[num15].Text) + 1.0;
							goto IL_1885;
							IL_1885:
							num = 361;
							num15 = (short)(num15 + 2);
							goto IL_1893;
							IL_1893:
							num = 362;
							num10 = (short)unchecked(num10 + 1);
							goto IL_18a1;
							IL_00fc:
							num = 21;
							fluidDatas[num5] = null;
							goto IL_010a;
							end_IL_0000_2:
							break;
						}
						num = 364;
						Grid1.ResumeLayout();
						break;
					}
					end_IL_0000:;
				}
				catch (object obj2) when (obj2 is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj2);
					try0000_dispatch = 7894;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private void PROii_version(string aFileToOpen)
		{
			string text = string.Empty;
			FileSystem.FileOpen(1, aFileToOpen, OpenMode.Input);
			checked
			{
				while (!FileSystem.EOF(1))
				{
					string @string = " VERSION";
					bool flag = false;
					string str = FileSystem.LineInput(1);
					str = Strings.Trim(str);
					if (Strings.InStr(str, @string) >= 1)
					{
						short num = (short)Strings.InStr(str, @string);
						str = Strings.Trim(Strings.Right(str, Strings.Len(str) - num));
						@string = "  ";
						num = (short)Strings.InStr(str, @string);
						str = Strings.Trim(Strings.Left(str, num));
						@string = " ";
						num = (short)Strings.InStr(str, @string);
						str = Strings.Trim(Strings.Right(str, Strings.Len(str) - num));
						num = (short)Strings.InStr(str, @string);
						if (num > 0)
						{
							str = Strings.Trim(Strings.Left(str, num));
						}
						if (Versioned.IsNumeric(str))
						{
							if (Operators.CompareString(str, Conversions.ToString(5.5), TextCompare: false) < 0)
							{
								PRO2_version = true;
							}
							if (Operators.CompareString(str, Conversions.ToString(5.5), TextCompare: false) >= 0)
							{
								PRO2_version = false;
							}
							flag = true;
						}
						if (PRO2_version)
						{
							text = " (Version < 5.5) ";
						}
						if (!PRO2_version)
						{
							text = " (Version >= 5.5) ";
						}
						text = Strings.UCase(aFileToOpen) + text;
					}
					if (flag)
					{
						FileSystem.FileClose(1);
						return;
					}
				}
				FileSystem.FileClose(1);
			}
		}

		private void PRO55()
		{
			int try0000_dispatch = -1;
			int num = default(int);
			string text = default(string);
			int num2 = default(int);
			int num3 = default(int);
			bool flag = default(bool);
			string text2 = default(string);
			string @string = default(string);
			string text3 = default(string);
			string text4 = default(string);
			string string2 = default(string);
			string string3 = default(string);
			string string4 = default(string);
			string string5 = default(string);
			string string6 = default(string);
			string string7 = default(string);
			short num5 = default(short);
			short num6 = default(short);
			short num7 = default(short);
			short num8 = default(short);
			short num9 = default(short);
			short num10 = default(short);
			int num11 = default(int);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					checked
					{
						switch (try0000_dispatch)
						{
						default:
							num = 1;
							text = string.Empty;
							goto IL_0009;
						case 3070:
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
									int num4 = unchecked(num2 + 1);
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
										goto IL_001d;
									case 5:
										goto IL_0027;
									case 6:
										goto IL_0031;
									case 7:
										goto IL_003b;
									case 8:
										goto IL_0045;
									case 9:
										goto IL_004f;
									case 10:
										goto IL_005a;
									case 11:
										goto IL_0065;
									case 12:
										goto IL_0070;
									case 13:
										goto IL_0085;
									case 14:
										goto IL_0099;
									case 17:
										goto IL_00a1;
									case 18:
										goto IL_00ad;
									case 19:
										goto IL_00ba;
									case 20:
										goto IL_00d6;
									case 15:
									case 16:
									case 21:
									case 22:
										goto IL_00dc;
									case 23:
										goto IL_00ea;
									case 24:
										goto IL_00f0;
									case 27:
										goto IL_00fd;
									case 28:
										goto IL_0109;
									case 29:
										goto IL_0119;
									case 30:
										goto IL_0121;
									case 31:
										goto IL_0131;
									case 32:
										goto IL_013e;
									case 33:
										goto IL_0150;
									case 25:
									case 26:
									case 34:
									case 35:
										goto IL_0156;
									case 36:
										goto IL_0164;
									case 37:
										goto IL_016a;
									case 40:
										goto IL_0174;
									case 41:
										goto IL_0180;
									case 42:
										goto IL_0190;
									case 43:
										goto IL_0198;
									case 38:
									case 39:
									case 44:
									case 45:
										goto IL_019e;
									case 46:
										goto IL_01ac;
									case 47:
										goto IL_01b2;
									case 50:
										goto IL_01bf;
									case 51:
										goto IL_01cb;
									case 52:
										goto IL_01d3;
									case 53:
										goto IL_01e0;
									case 54:
										goto IL_01f0;
									case 55:
										goto IL_01f8;
									case 56:
									case 57:
										goto IL_020b;
									case 58:
										goto IL_022b;
									case 48:
									case 49:
									case 59:
									case 60:
										goto IL_0231;
									case 61:
										goto IL_023f;
									case 62:
										goto IL_0253;
									case 65:
										goto IL_025e;
									case 66:
										goto IL_026a;
									case 67:
										goto IL_0272;
									case 68:
										goto IL_027f;
									case 69:
										goto IL_028f;
									case 70:
										goto IL_0297;
									case 71:
									case 72:
										goto IL_02aa;
									case 73:
										goto IL_02ca;
									case 74:
										goto IL_02d7;
									case 75:
										goto IL_02e4;
									case 76:
									case 77:
										goto IL_02ee;
									case 78:
										goto IL_02fb;
									case 79:
										goto IL_030a;
									case 80:
									case 81:
									case 82:
										goto IL_0312;
									case 83:
										goto IL_0332;
									case 84:
										goto IL_0338;
									case 63:
									case 64:
									case 85:
									case 86:
										goto IL_0349;
									case 87:
										goto IL_035a;
									case 88:
										goto IL_0367;
									case 89:
										goto IL_0377;
									case 90:
										goto IL_037f;
									case 91:
										goto IL_0392;
									case 92:
										goto IL_03ad;
									case 93:
									case 94:
										goto IL_03d9;
									case 95:
										goto IL_03df;
									case 98:
										goto IL_03ef;
									case 99:
										goto IL_03fb;
									case 100:
										goto IL_0403;
									case 101:
										goto IL_0410;
									case 102:
										goto IL_0418;
									case 103:
										goto IL_0428;
									case 104:
										goto IL_0430;
									case 105:
									case 106:
										goto IL_0443;
									case 107:
										goto IL_0463;
									case 108:
										goto IL_047e;
									case 109:
										goto IL_0490;
									case 110:
									case 111:
									case 112:
										goto IL_04bc;
									case 113:
										goto IL_04dc;
									case 96:
									case 97:
									case 114:
									case 115:
										goto IL_04e2;
									case 116:
										goto IL_04f3;
									case 117:
										goto IL_050c;
									case 120:
										goto IL_0517;
									case 121:
										goto IL_0523;
									case 122:
										goto IL_052b;
									case 123:
										goto IL_0538;
									case 124:
										goto IL_0548;
									case 125:
										goto IL_0550;
									case 126:
									case 127:
										goto IL_0563;
									case 128:
										goto IL_0583;
									case 129:
										goto IL_0598;
									case 130:
									case 131:
									case 132:
										goto IL_05af;
									case 133:
										goto IL_05d2;
									case 118:
									case 119:
									case 134:
									case 135:
										goto IL_05db;
									case 136:
										goto IL_05ec;
									case 137:
										goto IL_05fc;
									case 138:
										goto IL_060f;
									case 139:
										goto IL_061a;
									case 140:
										goto IL_0630;
									case 141:
										goto IL_064e;
									case 142:
										goto IL_0663;
									case 143:
									case 144:
									case 145:
										goto IL_0692;
									case 146:
										goto IL_069b;
									case 149:
										goto IL_06ae;
									case 150:
										goto IL_06bd;
									case 151:
										goto IL_06c8;
									case 152:
										goto IL_06d8;
									case 153:
										goto IL_06e3;
									case 154:
										goto IL_06f6;
									case 155:
										goto IL_0701;
									case 156:
									case 157:
										goto IL_0717;
									case 158:
										goto IL_073a;
									case 159:
										goto IL_0758;
									case 160:
										goto IL_076d;
									case 161:
									case 162:
									case 163:
										goto IL_079c;
									case 164:
										goto IL_07aa;
									case 165:
										goto IL_07b8;
									case 166:
										goto IL_07c6;
									case 167:
										goto IL_07d4;
									case 168:
										goto IL_07e2;
									case 169:
										goto IL_07f0;
									case 170:
										goto IL_0803;
									case 171:
										goto IL_0816;
									case 172:
										goto IL_082a;
									case 173:
										goto IL_083e;
									case 174:
										goto IL_0852;
									case 175:
										goto IL_0866;
									case 176:
										goto IL_08a2;
									case 147:
									case 148:
									case 177:
									case 178:
										goto IL_08ab;
									case 179:
										goto end_IL_0000_2;
									case 181:
										num = 181;
										modErrorHandling.ErrorHandler("PRO2.column");
										goto case 182;
									case 182:
										num = 182;
										ProjectData.ClearProjectError();
										if (num2 != 0)
										{
											continue;
										}
										throw ProjectData.CreateProjectError(-2146828268);
									default:
										goto end_IL_0000;
									case 180:
									case 183:
										goto end_IL_0000_3;
									}
									break;
								}
								goto default;
							}
							IL_00d6:
							num = 20;
							flag = true;
							goto IL_00dc;
							IL_0009:
							num = 2;
							text2 = string.Empty;
							goto IL_0013;
							IL_0013:
							num = 3;
							@string = string.Empty;
							goto IL_001d;
							IL_001d:
							num = 4;
							text3 = string.Empty;
							goto IL_0027;
							IL_0027:
							num = 5;
							text4 = string.Empty;
							goto IL_0031;
							IL_0031:
							num = 6;
							string2 = string.Empty;
							goto IL_003b;
							IL_003b:
							num = 7;
							string3 = string.Empty;
							goto IL_0045;
							IL_0045:
							num = 8;
							string4 = string.Empty;
							goto IL_004f;
							IL_004f:
							num = 9;
							string5 = string.Empty;
							goto IL_005a;
							IL_005a:
							num = 10;
							string6 = string.Empty;
							goto IL_0065;
							IL_0065:
							num = 11;
							string7 = string.Empty;
							goto IL_0070;
							IL_0070:
							num = 12;
							text = Strings.Trim(Column.Text);
							goto IL_0085;
							IL_0085:
							num = 13;
							FileSystem.FileOpen(1, mFileToOpen, OpenMode.Input);
							goto IL_0099;
							IL_0099:
							num = 14;
							flag = false;
							goto IL_00dc;
							IL_00dc:
							num = 16;
							if (!(flag | FileSystem.EOF(1)))
							{
								goto IL_00a1;
							}
							goto IL_00ea;
							IL_00ea:
							num = 23;
							flag = false;
							goto IL_00f0;
							IL_00f0:
							num = 24;
							@string = "TRAY LOADING";
							goto IL_0156;
							IL_0156:
							num = 26;
							if (!(flag | FileSystem.EOF(1)))
							{
								goto IL_00fd;
							}
							goto IL_0164;
							IL_0164:
							num = 36;
							flag = false;
							goto IL_016a;
							IL_016a:
							num = 37;
							@string = text2;
							goto IL_019e;
							IL_019e:
							num = 39;
							if (!(flag | FileSystem.EOF(1)))
							{
								goto IL_0174;
							}
							goto IL_01ac;
							IL_01ac:
							num = 46;
							flag = false;
							goto IL_01b2;
							IL_01b2:
							num = 47;
							@string = " ";
							goto IL_0231;
							IL_0231:
							num = 49;
							if (!(flag | FileSystem.EOF(1)))
							{
								goto IL_01bf;
							}
							goto IL_023f;
							IL_023f:
							num = 61;
							vtt[Conversions.ToInteger(text2)] = text3;
							goto IL_0253;
							IL_0253:
							num = 62;
							flag = false;
							goto IL_0349;
							IL_0349:
							num = 64;
							if (!(flag | FileSystem.EOF(1)))
							{
								goto IL_025e;
							}
							goto IL_035a;
							IL_035a:
							num = 87;
							text2 = Strings.Trim(text3);
							goto IL_0367;
							IL_0367:
							num = 88;
							num5 = (short)Strings.InStr(text2, @string);
							goto IL_0377;
							IL_0377:
							num = 89;
							if (num5 >= 1)
							{
								goto IL_037f;
							}
							goto IL_03d9;
							IL_037f:
							num = 90;
							text3 = Strings.Trim(Strings.Left(text2, num5));
							goto IL_0392;
							IL_0392:
							num = 91;
							text2 = Strings.Trim(Strings.Right(text2, Strings.Len(text2) - num5));
							goto IL_03ad;
							IL_03ad:
							num = 92;
							vtt[Conversions.ToInteger(text3)] = vtt[Conversions.ToInteger(text3)] + "  " + text2;
							goto IL_03d9;
							IL_03d9:
							num = 94;
							flag = false;
							goto IL_03df;
							IL_03df:
							num = 95;
							@string = " ";
							goto IL_04e2;
							IL_04e2:
							num = 97;
							if (!(flag | FileSystem.EOF(1)))
							{
								goto IL_03ef;
							}
							goto IL_04f3;
							IL_04f3:
							num = 116;
							vft[Conversions.ToInteger(text2)] = Strings.Trim(text4);
							goto IL_050c;
							IL_050c:
							num = 117;
							flag = false;
							goto IL_05db;
							IL_05db:
							num = 119;
							if (!(flag | FileSystem.EOF(1)))
							{
								goto IL_0517;
							}
							goto IL_05ec;
							IL_05ec:
							num = 136;
							text2 = Strings.Trim(text3);
							goto IL_05fc;
							IL_05fc:
							num = 137;
							num5 = (short)Strings.InStr(text2, @string);
							goto IL_060f;
							IL_060f:
							num = 138;
							if (num5 >= 1)
							{
								goto IL_061a;
							}
							goto IL_0692;
							IL_061a:
							num = 139;
							text3 = Strings.Trim(Strings.Left(text2, num5));
							goto IL_0630;
							IL_0630:
							num = 140;
							text2 = Strings.Trim(Strings.Right(text2, Strings.Len(text2) - num5));
							goto IL_064e;
							IL_064e:
							num = 141;
							if (Conversions.ToInteger(text3) <= 300)
							{
								goto IL_0663;
							}
							goto IL_0692;
							IL_0663:
							num = 142;
							vft[Conversions.ToInteger(text3)] = vft[Conversions.ToInteger(text3)] + "  " + text2;
							goto IL_0692;
							IL_0692:
							num = 145;
							flag = false;
							goto IL_069b;
							IL_069b:
							num = 146;
							@string = " ";
							goto IL_08ab;
							IL_08ab:
							num = 148;
							if (flag | FileSystem.EOF(1))
							{
								break;
							}
							goto IL_06ae;
							IL_06ae:
							num = 149;
							text2 = FileSystem.LineInput(1);
							goto IL_06bd;
							IL_06bd:
							num = 150;
							text4 = text2;
							goto IL_06c8;
							IL_06c8:
							num = 151;
							text2 = Strings.Trim(text2);
							goto IL_06d8;
							IL_06d8:
							num = 152;
							text3 = text2;
							goto IL_06e3;
							IL_06e3:
							num = 153;
							num5 = (short)Strings.InStr(text2, @string);
							goto IL_06f6;
							IL_06f6:
							num = 154;
							if (num5 >= 1)
							{
								goto IL_0701;
							}
							goto IL_0717;
							IL_0701:
							num = 155;
							text2 = Strings.Trim(Strings.Left(text2, num5));
							goto IL_0717;
							IL_0717:
							num = 157;
							if (Versioned.IsNumeric(text2) & (Conversion.Val(text2) > 1.0))
							{
								goto IL_073a;
							}
							goto IL_079c;
							IL_073a:
							num = 158;
							text3 = Strings.Trim(Strings.Right(text3, Strings.Len(text3) - num5));
							goto IL_0758;
							IL_0758:
							num = 159;
							if (Conversions.ToInteger(text2) <= 300)
							{
								goto IL_076d;
							}
							goto IL_079c;
							IL_076d:
							num = 160;
							vft[Conversions.ToInteger(text2)] = vft[Conversions.ToInteger(text2)] + "  " + text3;
							goto IL_079c;
							IL_079c:
							num = 163;
							string2 = "TRAY NET";
							goto IL_07aa;
							IL_07aa:
							num = 164;
							string3 = "COMP";
							goto IL_07b8;
							IL_07b8:
							num = 165;
							string4 = "DENS";
							goto IL_07c6;
							IL_07c6:
							num = 166;
							string5 = "PROP";
							goto IL_07d4;
							IL_07d4:
							num = 167;
							string6 = "ENTH";
							goto IL_07e2;
							IL_07e2:
							num = 168;
							string7 = "VALU";
							goto IL_07f0;
							IL_07f0:
							num = 169;
							num5 = (short)Strings.InStr(text4, string2);
							goto IL_0803;
							IL_0803:
							num = 170;
							num6 = (short)Strings.InStr(text4, string3);
							goto IL_0816;
							IL_0816:
							num = 171;
							num7 = (short)Strings.InStr(text4, string4);
							goto IL_082a;
							IL_082a:
							num = 172;
							num8 = (short)Strings.InStr(text4, string5);
							goto IL_083e;
							IL_083e:
							num = 173;
							num9 = (short)Strings.InStr(text4, string6);
							goto IL_0852;
							IL_0852:
							num = 174;
							num10 = (short)Strings.InStr(text4, string7);
							goto IL_0866;
							IL_0866:
							num = 175;
							if (unchecked(num5 >= 1 || num6 >= 1 || num7 >= 1 || num8 >= 1 || num9 >= 1 || num10 >= 1))
							{
								goto IL_08a2;
							}
							goto IL_08ab;
							IL_08a2:
							num = 176;
							flag = true;
							goto IL_08ab;
							IL_0517:
							num = 120;
							text2 = FileSystem.LineInput(1);
							goto IL_0523;
							IL_0523:
							num = 121;
							text3 = text2;
							goto IL_052b;
							IL_052b:
							num = 122;
							text2 = Strings.Trim(text2);
							goto IL_0538;
							IL_0538:
							num = 123;
							num5 = (short)Strings.InStr(text2, @string);
							goto IL_0548;
							IL_0548:
							num = 124;
							if (num5 >= 1)
							{
								goto IL_0550;
							}
							goto IL_0563;
							IL_0550:
							num = 125;
							text2 = Strings.Trim(Strings.Left(text2, num5));
							goto IL_0563;
							IL_0563:
							num = 127;
							if (Versioned.IsNumeric(text2) & (Conversion.Val(text2) > 1.0))
							{
								goto IL_0583;
							}
							goto IL_05af;
							IL_0583:
							num = 128;
							if (Conversions.ToInteger(text2) <= 300)
							{
								goto IL_0598;
							}
							goto IL_05af;
							IL_0598:
							num = 129;
							vft[Conversions.ToInteger(text2)] = text3;
							goto IL_05af;
							IL_05af:
							num = 132;
							if (Versioned.IsNumeric(text2) & (Conversion.Val(text2) == 1.0))
							{
								goto IL_05d2;
							}
							goto IL_05db;
							IL_05d2:
							num = 133;
							flag = true;
							goto IL_05db;
							IL_03ef:
							num = 98;
							text2 = FileSystem.LineInput(1);
							goto IL_03fb;
							IL_03fb:
							num = 99;
							text4 = text2;
							goto IL_0403;
							IL_0403:
							num = 100;
							text2 = Strings.Trim(text2);
							goto IL_0410;
							IL_0410:
							num = 101;
							text3 = text2;
							goto IL_0418;
							IL_0418:
							num = 102;
							num5 = (short)Strings.InStr(text2, @string);
							goto IL_0428;
							IL_0428:
							num = 103;
							if (num5 >= 1)
							{
								goto IL_0430;
							}
							goto IL_0443;
							IL_0430:
							num = 104;
							text2 = Strings.Trim(Strings.Left(text2, num5));
							goto IL_0443;
							IL_0443:
							num = 106;
							if (Versioned.IsNumeric(text2) & (Conversion.Val(text2) > 1.0))
							{
								goto IL_0463;
							}
							goto IL_04bc;
							IL_0463:
							num = 107;
							text3 = Strings.Trim(Strings.Right(text3, Strings.Len(text3) - num5));
							goto IL_047e;
							IL_047e:
							num = 108;
							if (Conversions.ToInteger(text2) <= 300)
							{
								goto IL_0490;
							}
							goto IL_04bc;
							IL_0490:
							num = 109;
							vtt[Conversions.ToInteger(text2)] = vtt[Conversions.ToInteger(text2)] + "  " + text3;
							goto IL_04bc;
							IL_04bc:
							num = 112;
							if (Versioned.IsNumeric(text2) & (Conversion.Val(text2) == 1.0))
							{
								goto IL_04dc;
							}
							goto IL_04e2;
							IL_04dc:
							num = 113;
							flag = true;
							goto IL_04e2;
							IL_025e:
							num = 65;
							text2 = FileSystem.LineInput(1);
							goto IL_026a;
							IL_026a:
							num = 66;
							text3 = text2;
							goto IL_0272;
							IL_0272:
							num = 67;
							text2 = Strings.Trim(text2);
							goto IL_027f;
							IL_027f:
							num = 68;
							num5 = (short)Strings.InStr(text2, @string);
							goto IL_028f;
							IL_028f:
							num = 69;
							if (num5 >= 1)
							{
								goto IL_0297;
							}
							goto IL_02aa;
							IL_0297:
							num = 70;
							text2 = Strings.Trim(Strings.Left(text2, num5));
							goto IL_02aa;
							IL_02aa:
							num = 72;
							if (Versioned.IsNumeric(text2) & (Conversion.Val(text2) > 1.0))
							{
								goto IL_02ca;
							}
							goto IL_0312;
							IL_02ca:
							num = 73;
							num11 = Conversions.ToInteger(text2);
							goto IL_02d7;
							IL_02d7:
							num = 74;
							if (num11 == 301)
							{
								goto IL_02e4;
							}
							goto IL_02ee;
							IL_02e4:
							num = 75;
							InformAboutTraynumberCap();
							goto IL_02ee;
							IL_02ee:
							num = 77;
							if (num11 <= 300)
							{
								goto IL_02fb;
							}
							goto IL_0312;
							IL_02fb:
							num = 78;
							vtt[num11] = text3;
							goto IL_030a;
							IL_030a:
							num = 79;
							text4 = text2;
							goto IL_0312;
							IL_0312:
							num = 82;
							if (Versioned.IsNumeric(text2) & (Conversion.Val(text2) == 1.0))
							{
								goto IL_0332;
							}
							goto IL_0349;
							IL_0332:
							num = 83;
							flag = true;
							goto IL_0338;
							IL_0338:
							num = 84;
							totts.Text = text4;
							goto IL_0349;
							IL_01bf:
							num = 50;
							text2 = FileSystem.LineInput(1);
							goto IL_01cb;
							IL_01cb:
							num = 51;
							text3 = text2;
							goto IL_01d3;
							IL_01d3:
							num = 52;
							text2 = Strings.Trim(text2);
							goto IL_01e0;
							IL_01e0:
							num = 53;
							num5 = (short)Strings.InStr(text2, @string);
							goto IL_01f0;
							IL_01f0:
							num = 54;
							if (num5 >= 1)
							{
								goto IL_01f8;
							}
							goto IL_020b;
							IL_01f8:
							num = 55;
							text2 = Strings.Trim(Strings.Left(text2, num5));
							goto IL_020b;
							IL_020b:
							num = 57;
							if (Versioned.IsNumeric(text2) & (Conversion.Val(text2) == 1.0))
							{
								goto IL_022b;
							}
							goto IL_0231;
							IL_022b:
							num = 58;
							flag = true;
							goto IL_0231;
							IL_0174:
							num = 40;
							text3 = FileSystem.LineInput(1);
							goto IL_0180;
							IL_0180:
							num = 41;
							num5 = (short)Strings.InStr(text3, text2);
							goto IL_0190;
							IL_0190:
							num = 42;
							if (num5 >= 1)
							{
								goto IL_0198;
							}
							goto IL_019e;
							IL_0198:
							num = 43;
							flag = true;
							goto IL_019e;
							IL_00fd:
							num = 27;
							text2 = FileSystem.LineInput(1);
							goto IL_0109;
							IL_0109:
							num = 28;
							num5 = (short)Strings.InStr(text2, @string);
							goto IL_0119;
							IL_0119:
							num = 29;
							if (num5 >= 1)
							{
								goto IL_0121;
							}
							goto IL_0156;
							IL_0121:
							num = 30;
							text2 = Strings.Left(text2, num5 - 1);
							goto IL_0131;
							IL_0131:
							num = 31;
							text2 = Strings.Trim(text2);
							goto IL_013e;
							IL_013e:
							num = 32;
							text2 = "PAGE P-" + text2;
							goto IL_0150;
							IL_0150:
							num = 33;
							flag = true;
							goto IL_0156;
							IL_00a1:
							num = 17;
							text2 = FileSystem.LineInput(1);
							goto IL_00ad;
							IL_00ad:
							num = 18;
							text2 = Strings.Trim(text2);
							goto IL_00ba;
							IL_00ba:
							num = 19;
							if (Operators.CompareString(Strings.Mid(text2, 1, Strings.Len(text)), text, TextCompare: false) == 0)
							{
								goto IL_00d6;
							}
							goto IL_00dc;
							end_IL_0000_2:
							break;
						}
						num = 179;
						FileSystem.FileClose(1);
						break;
					}
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 3070;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private void mainunits()
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			string empty3 = string.Empty;
			string empty4 = string.Empty;
			string str = string.Empty;
			string empty5 = string.Empty;
			string empty6 = string.Empty;
			string empty7 = string.Empty;
			string empty8 = string.Empty;
			string empty9 = string.Empty;
			string empty10 = string.Empty;
			string empty11 = string.Empty;
			string empty12 = string.Empty;
			string empty13 = string.Empty;
			string empty14 = string.Empty;
			string empty15 = string.Empty;
			string empty16 = string.Empty;
			string empty17 = string.Empty;
			int num = -1;
			int num2 = -1;
			string empty18 = string.Empty;
			string empty19 = string.Empty;
			string empty20 = string.Empty;
			string empty21 = string.Empty;
			string empty22 = string.Empty;
			string empty23 = string.Empty;
			string empty24 = string.Empty;
			string empty25 = string.Empty;
			string empty26 = string.Empty;
			faktor1 = false;
			faktor2 = false;
			faktor3 = false;
			faktor4 = false;
			faktor5 = false;
			faktor6 = false;
			empty = Strings.Trim(Column.Text);
			bool flag = false;
			FileSystem.FileOpen(1, mFileToOpen, OpenMode.Input);
			checked
			{
				while (!FileSystem.EOF(1))
				{
					empty2 = FileSystem.LineInput(1);
					empty2 = Strings.Trim(empty2);
					if (Operators.CompareString(Strings.Mid(empty2, 1, Strings.Len(empty)), empty, TextCompare: false) != 0)
					{
						continue;
					}
					do
					{
						empty2 = FileSystem.LineInput(1);
						if (Operators.CompareString(Strings.Mid(empty2, 14, 12), "TRAY LOADING", TextCompare: false) != 0)
						{
							continue;
						}
						empty2 = Strings.Mid(empty2, 2, 5);
						empty2 = Strings.Trim(empty2);
						empty13 = "PAGE P-" + empty2;
						while (!flag)
						{
							empty3 = FileSystem.LineInput(1);
							if (Operators.CompareString(Strings.Mid(empty3, 132 - Strings.Len(empty13), Strings.Len(empty13)), empty13, TextCompare: false) == 0)
							{
								flag = true;
							}
						}
						flag = false;
						while (!flag)
						{
							empty4 = FileSystem.LineInput(1);
							empty4 = Strings.Trim(empty4);
							if (Operators.CompareString(Strings.UCase(Strings.Mid(empty4, 1, 7)), "DENSITY", TextCompare: false) == 0)
							{
								flag = true;
							}
						}
						str = FileSystem.LineInput(1);
						str = FileSystem.LineInput(1);
					}
					while (!FileSystem.EOF(1));
				}
				FileSystem.FileClose(1);
				str = Strings.Trim(str);
				empty14 = "  ";
				empty15 = Strings.Left(str, Strings.InStr(str, empty14));
				empty15 = "[" + Strings.Trim(empty15) + "]";
				empty5 = Strings.Right(str, Strings.Len(str) - Strings.InStr(str, empty14));
				empty5 = Strings.Trim(empty5);
				empty16 = Strings.Left(empty5, Strings.InStr(empty5, empty14));
				empty16 = "[" + Strings.Trim(empty16) + "]";
				empty6 = Strings.Right(empty5, Strings.Len(empty5) - Strings.InStr(empty5, empty14));
				empty6 = Strings.Trim(empty6);
				empty17 = Strings.Left(empty6, Strings.InStr(empty6, empty14));
				empty17 = Strings.Trim(empty17);
				num = Strings.InStr(empty17, "*");
				num2 = Strings.InStr(empty17, " ");
				if (unchecked(num > 1 || num2 > 1))
				{
					if (num <= 1)
					{
						num = num2;
					}
					empty18 = Strings.Left(empty17, num - 1);
					empty17 = Strings.Right(empty17, Strings.Len(empty17) - num);
					empty18 = Strings.Trim(empty18);
					if ((Strings.Len(empty18) == 1) & (Operators.CompareString(empty18, "K", TextCompare: false) == 0))
					{
						faktor1 = false;
					}
					if ((Strings.Len(empty18) == 1) & (Operators.CompareString(empty18, "M", TextCompare: false) == 0))
					{
						faktor1 = false;
						faktor3 = true;
					}
					if ((Operators.CompareString(Strings.Trim(empty17), "KG/HR", TextCompare: false) == 0) & faktor3)
					{
						faktor4 = true;
					}
				}
				else
				{
					faktor1 = true;
				}
				empty17 = "[" + Strings.Trim(empty17) + "]";
				empty7 = Strings.Right(empty6, Strings.Len(empty6) - Strings.InStr(empty6, empty14));
				empty7 = Strings.Trim(empty7);
				empty19 = Strings.Left(empty7, Strings.InStr(empty7, empty14));
				empty19 = "[" + Strings.Trim(empty19) + "]";
				empty8 = Strings.Right(empty7, Strings.Len(empty7) - Strings.InStr(empty7, empty14));
				empty8 = Strings.Trim(empty8);
				empty20 = Strings.Left(empty8, Strings.InStr(empty8, empty14));
				empty20 = "[" + Strings.Trim(empty20) + "]";
				empty9 = Strings.Right(empty8, Strings.Len(empty8) - Strings.InStr(empty8, empty14));
				empty9 = Strings.Trim(empty9);
				empty21 = Strings.Left(empty9, Strings.InStr(empty9, empty14));
				empty21 = "[" + Strings.Trim(empty21) + "]";
				empty22 = Strings.Right(empty9, Strings.Len(empty9) - Strings.InStr(empty9, empty14));
				empty22 = Strings.Trim(empty22);
				empty23 = Strings.Left(empty22, Strings.InStr(empty22, empty14));
				empty23 = Strings.Trim(empty23);
				num = Strings.InStr(empty23, "*");
				num2 = Strings.InStr(empty23, " ");
				if (unchecked(num > 1 || num2 > 1))
				{
					if (num <= 1)
					{
						num = num2;
					}
					empty18 = Strings.Left(empty23, num - 1);
					empty23 = Strings.Right(empty23, Strings.Len(empty23) - num);
					empty18 = Strings.Trim(empty18);
					if ((Strings.Len(empty18) == 1) & (Operators.CompareString(empty18, "K", TextCompare: false) == 0))
					{
						faktor2 = false;
					}
					if ((Strings.Len(empty18) == 1) & (Operators.CompareString(empty18, "M", TextCompare: false) == 0))
					{
						faktor2 = false;
						faktor5 = true;
					}
					if ((Operators.CompareString(Strings.Trim(empty23), "KG/HR", TextCompare: false) == 0) & faktor5)
					{
						faktor6 = true;
					}
				}
				else
				{
					faktor2 = true;
				}
				empty23 = "[" + Strings.Trim(empty23) + "]";
				empty10 = Strings.Right(empty22, Strings.Len(empty22) - Strings.InStr(empty22, empty14));
				empty10 = Strings.Trim(empty10);
				empty24 = Strings.Left(empty10, Strings.InStr(empty10, empty14));
				empty24 = "[" + Strings.Trim(empty24) + "]";
				empty11 = Strings.Right(empty10, Strings.Len(empty10) - Strings.InStr(empty10, empty14));
				empty11 = Strings.Trim(empty11);
				empty25 = Strings.Left(empty11, Strings.InStr(empty11, empty14));
				empty25 = "[" + Strings.Trim(empty25) + "]";
				empty12 = Strings.Right(empty11, Strings.Len(empty11) - Strings.InStr(empty11, empty14));
				empty26 = "[" + Strings.Trim(empty12) + "]";
				Grid1.PushCurrentCell();
				Grid1.WrapperCol = 1;
				Grid1.WrapperRow = 0;
				Grid1.Text = empty19;
				Grid1.WrapperCol = 2;
				Grid1.WrapperRow = 0;
				Grid1.Text = empty17;
				text_unit = empty17;
				Grid1.WrapperCol = 3;
				Grid1.WrapperRow = 0;
				Grid1.Text = empty24;
				Grid1.WrapperCol = 4;
				Grid1.WrapperRow = 0;
				Grid1.Text = empty23;
				Grid1.WrapperCol = 5;
				Grid1.WrapperRow = 0;
				Grid1.Text = empty25;
				Grid1.WrapperCol = 6;
				Grid1.WrapperRow = 0;
				Grid1.Text = empty20;
				Grid1.WrapperCol = 7;
				Grid1.WrapperRow = 0;
				Grid1.Text = empty26;
				Grid1.PopCurrentCell();
			}
		}

		private void PRO5()
		{
			int try0000_dispatch = -1;
			int num = default(int);
			string text2 = default(string);
			int num2 = default(int);
			int num3 = default(int);
			object obj = default(object);
			string text = default(string);
			string text3 = default(string);
			string text4 = default(string);
			string str = default(string);
			short num5 = default(short);
			bool flag = default(bool);
			bool flag2 = default(bool);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						text2 = Strings.Trim(Column.Text);
						goto IL_0014;
					case 1219:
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
									goto IL_0014;
								case 5:
									goto IL_002c;
								case 6:
									goto IL_0037;
								case 7:
									goto IL_0043;
								case 8:
								case 9:
									goto IL_0061;
								case 10:
									goto IL_006d;
								case 11:
									goto IL_008a;
								case 12:
								case 13:
									goto IL_0096;
								case 14:
									goto IL_00b6;
								case 15:
									goto IL_00c5;
								case 16:
									goto IL_00d2;
								case 19:
									goto IL_00e9;
								case 20:
									goto IL_00f5;
								case 21:
									goto IL_0122;
								case 22:
									goto IL_0129;
								case 23:
									goto IL_0134;
								case 24:
									goto IL_013a;
								case 25:
								case 26:
									goto IL_0140;
								case 27:
									goto IL_014c;
								case 28:
									goto IL_015a;
								case 29:
									goto IL_016a;
								case 30:
									goto IL_0188;
								case 31:
									goto IL_018e;
								case 33:
								case 34:
									goto IL_01a9;
								case 35:
									goto IL_01ca;
								case 36:
								case 37:
									goto IL_01d0;
								case 38:
									goto IL_0202;
								case 39:
									goto IL_020d;
								case 40:
								case 41:
									goto IL_021c;
								case 32:
								case 42:
									goto IL_0230;
								case 43:
									goto IL_0237;
								case 44:
									goto IL_0241;
								case 45:
								case 46:
									goto IL_025a;
								case 47:
									goto IL_0265;
								case 48:
								case 49:
									goto IL_0283;
								case 50:
									goto IL_028f;
								case 51:
									goto IL_029d;
								case 52:
									goto IL_02ad;
								case 53:
									goto IL_02d0;
								case 54:
								case 55:
									goto IL_02ee;
								case 17:
								case 18:
								case 56:
								case 57:
									goto IL_0302;
								case 59:
									goto IL_0313;
								case 60:
									goto IL_0317;
								case 58:
								case 62:
								case 63:
									goto IL_0334;
								case 3:
								case 4:
								case 64:
								case 65:
									goto IL_0343;
								case 66:
									goto end_IL_0000_2;
								case 68:
									num = 68;
									modErrorHandling.ErrorHandler("PRO2.column");
									goto case 69;
								case 69:
									num = 69;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 61:
								case 67:
								case 70:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_02d0:
						num = 53;
						vft[checked((int)Math.Round(mdlSupport.CNum(Conversions.ToString(obj))))] = text;
						goto IL_02ee;
						IL_0014:
						num = 2;
						FileSystem.FileOpen(1, mFileToOpen, OpenMode.Input);
						goto IL_0343;
						IL_0343:
						num = 4;
						if (FileSystem.EOF(1))
						{
							break;
						}
						goto IL_002c;
						IL_002c:
						num = 5;
						text3 = FileSystem.LineInput(1);
						goto IL_0037;
						IL_0037:
						num = 6;
						text3 = Strings.Trim(text3);
						goto IL_0043;
						IL_0043:
						num = 7;
						if (Operators.CompareString(Strings.Mid(text3, 1, Strings.Len(text2)), text2, TextCompare: false) == 0)
						{
							goto IL_0061;
						}
						goto IL_0343;
						IL_0061:
						num = 9;
						text3 = FileSystem.LineInput(1);
						goto IL_006d;
						IL_006d:
						num = 10;
						if (Operators.CompareString(Strings.Mid(text3, 14, 13), "TOWER DIAGRAM", TextCompare: false) == 0)
						{
							goto IL_008a;
						}
						goto IL_0096;
						IL_008a:
						num = 11;
						text3 = FileSystem.LineInput(1);
						goto IL_0096;
						IL_0096:
						num = 13;
						if (Operators.CompareString(Strings.Mid(text3, 14, 12), "TRAY LOADING", TextCompare: false) == 0)
						{
							goto IL_00b6;
						}
						goto IL_0313;
						IL_00b6:
						num = 14;
						text3 = Strings.Mid(text3, 2, 5);
						goto IL_00c5;
						IL_00c5:
						num = 15;
						text3 = Strings.Trim(text3);
						goto IL_00d2;
						IL_00d2:
						num = 16;
						text4 = "PAGE P-" + text3;
						goto IL_0302;
						IL_0302:
						num = 18;
						if (!FileSystem.EOF(1))
						{
							goto IL_00e9;
						}
						goto IL_0334;
						IL_0334:
						num = 63;
						if (!FileSystem.EOF(1))
						{
							goto IL_0061;
						}
						goto IL_0343;
						IL_00e9:
						num = 19;
						str = FileSystem.LineInput(1);
						goto IL_00f5;
						IL_00f5:
						num = 20;
						if (Operators.CompareString(Strings.Mid(str, checked(132 - Strings.Len(text4)), Strings.Len(text4)), text4, TextCompare: false) == 0)
						{
							goto IL_0122;
						}
						goto IL_0302;
						IL_0122:
						num = 21;
						num5 = 0;
						goto IL_0129;
						IL_0129:
						num = 22;
						obj = 0;
						goto IL_0134;
						IL_0134:
						num = 23;
						flag = false;
						goto IL_013a;
						IL_013a:
						num = 24;
						flag2 = false;
						goto IL_0140;
						IL_0140:
						num = 26;
						text = FileSystem.LineInput(1);
						goto IL_014c;
						IL_014c:
						num = 27;
						obj = Strings.Mid(text, 1, 5);
						goto IL_015a;
						IL_015a:
						num = 28;
						obj = Strings.Trim(Conversions.ToString(obj));
						goto IL_016a;
						IL_016a:
						num = 29;
						if (mdlSupport.CNum(Conversions.ToString(obj)) == 1.0 && flag2)
						{
							goto IL_0188;
						}
						goto IL_01a9;
						IL_0188:
						num = 30;
						flag = true;
						goto IL_018e;
						IL_018e:
						num = 31;
						totts.Text = Conversions.ToString((int)num5);
						goto IL_0230;
						IL_01a9:
						num = 34;
						if (mdlSupport.CNum(Conversions.ToString(obj)) == 1.0 && !flag)
						{
							goto IL_01ca;
						}
						goto IL_01d0;
						IL_01ca:
						num = 35;
						flag2 = true;
						goto IL_01d0;
						IL_01d0:
						num = 37;
						if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(obj)) && !flag && Strings.Len(RuntimeHelpers.GetObjectValue(obj)) >= 1 && Operators.ConditionalCompareObjectGreaterEqual(obj, num5, TextCompare: false))
						{
							goto IL_0202;
						}
						goto IL_021c;
						IL_02ee:
						num = 55;
						if (mdlSupport.CNum(Conversions.ToString(obj)) != (double)num5)
						{
							goto IL_0283;
						}
						goto IL_0302;
						IL_0313:
						num = 59;
						goto IL_0317;
						IL_0317:
						num = 60;
						FileSystem.FileClose(1);
						goto end_IL_0000_3;
						IL_0202:
						num = 38;
						num5 = checked((short)(num5 + 1));
						goto IL_020d;
						IL_020d:
						num = 39;
						vtt[num5] = text;
						goto IL_021c;
						IL_021c:
						num = 41;
						if (!(flag || num5 == 300))
						{
							goto IL_0140;
						}
						goto IL_0230;
						IL_0230:
						num = 42;
						if (!flag)
						{
							goto IL_0237;
						}
						goto IL_025a;
						IL_0237:
						num = 43;
						InformAboutTraynumberCap();
						goto IL_0241;
						IL_0241:
						num = 44;
						totts.Text = Conversions.ToString(300);
						goto IL_025a;
						IL_025a:
						num = 46;
						obj = 1;
						goto IL_0265;
						IL_0265:
						num = 47;
						vft[checked((int)Math.Round(mdlSupport.CNum(Conversions.ToString(obj))))] = text;
						goto IL_0283;
						IL_0283:
						num = 49;
						text = FileSystem.LineInput(1);
						goto IL_028f;
						IL_028f:
						num = 50;
						obj = Strings.Mid(text, 1, 5);
						goto IL_029d;
						IL_029d:
						num = 51;
						obj = Strings.Trim(Conversions.ToString(obj));
						goto IL_02ad;
						IL_02ad:
						num = 52;
						if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(obj)) & (Strings.Len(RuntimeHelpers.GetObjectValue(obj)) >= 1))
						{
							goto IL_02d0;
						}
						goto IL_02ee;
						end_IL_0000_2:
						break;
					}
					num = 66;
					FileSystem.FileClose(1);
					break;
					end_IL_0000:;
				}
				catch (object obj2) when (obj2 is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj2);
					try0000_dispatch = 1219;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private void InformAboutTraynumberCap()
		{
			MessageBox.Show($"Too many Trays, only the first {300} are imported.", "File too large", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}

		private void mainunits55()
		{
			int try0000_dispatch = -1;
			int num = default(int);
			string text = default(string);
			int num2 = default(int);
			int num3 = default(int);
			bool flag = default(bool);
			string text2 = default(string);
			string @string = default(string);
			string string2 = default(string);
			string text3 = default(string);
			string text4 = default(string);
			string text5 = default(string);
			string string3 = default(string);
			string str = default(string);
			string text6 = default(string);
			string text7 = default(string);
			string str2 = default(string);
			string text8 = default(string);
			string value = default(string);
			string text9 = default(string);
			string text10 = default(string);
			string text11 = default(string);
			string text12 = default(string);
			string str3 = default(string);
			string str4 = default(string);
			string str5 = default(string);
			string text13 = default(string);
			string text14 = default(string);
			string text15 = default(string);
			string str6 = default(string);
			string text16 = default(string);
			string str7 = default(string);
			string str8 = default(string);
			string text17 = default(string);
			short num5 = default(short);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					checked
					{
						switch (try0000_dispatch)
						{
						default:
							num = 1;
							text = string.Empty;
							goto IL_0009;
						case 4482:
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
									int num4 = unchecked(num2 + 1);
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
										goto IL_001d;
									case 5:
										goto IL_0027;
									case 6:
										goto IL_0031;
									case 7:
										goto IL_003b;
									case 8:
										goto IL_0045;
									case 9:
										goto IL_004f;
									case 10:
										goto IL_005a;
									case 11:
										goto IL_0065;
									case 12:
										goto IL_0070;
									case 13:
										goto IL_007b;
									case 14:
										goto IL_0086;
									case 15:
										goto IL_0090;
									case 16:
										goto IL_009a;
									case 17:
										goto IL_00a4;
									case 18:
										goto IL_00af;
									case 19:
										goto IL_00ba;
									case 20:
										goto IL_00c5;
									case 21:
										goto IL_00d0;
									case 22:
										goto IL_00db;
									case 23:
										goto IL_00e6;
									case 24:
										goto IL_00f1;
									case 25:
										goto IL_00fc;
									case 26:
										goto IL_0107;
									case 27:
										goto IL_0112;
									case 28:
										goto IL_011d;
									case 29:
										goto IL_0128;
									case 30:
										goto IL_0133;
									case 31:
										goto IL_013e;
									case 32:
										goto IL_0149;
									case 33:
										goto IL_0154;
									case 34:
										goto IL_015f;
									case 35:
										goto IL_016a;
									case 36:
										goto IL_0175;
									case 37:
										goto IL_018a;
									case 38:
										goto IL_019e;
									case 41:
										goto IL_01a7;
									case 42:
										goto IL_01b3;
									case 43:
										goto IL_01c0;
									case 44:
										goto IL_01dc;
									case 39:
									case 40:
									case 45:
									case 46:
										goto IL_01e3;
									case 47:
										goto IL_01f2;
									case 48:
										goto IL_01f9;
									case 51:
										goto IL_0206;
									case 52:
										goto IL_0212;
									case 53:
										goto IL_0223;
									case 54:
										goto IL_022c;
									case 55:
										goto IL_023d;
									case 56:
										goto IL_024a;
									case 57:
										goto IL_025c;
									case 49:
									case 50:
									case 58:
									case 59:
										goto IL_0263;
									case 60:
										goto IL_0272;
									case 61:
										goto IL_0279;
									case 64:
										goto IL_0283;
									case 65:
										goto IL_028f;
									case 66:
										goto IL_02a0;
									case 67:
										goto IL_02a9;
									case 62:
									case 63:
									case 68:
									case 69:
										goto IL_02b0;
									case 70:
										goto IL_02bf;
									case 71:
										goto IL_02c6;
									case 74:
										goto IL_02d8;
									case 75:
										goto IL_02e4;
									case 76:
										goto IL_02f1;
									case 77:
										goto IL_0302;
									case 78:
										goto IL_030b;
									case 72:
									case 73:
									case 79:
									case 80:
										goto IL_0312;
									case 81:
										goto IL_0321;
									case 82:
										goto IL_032d;
									case 83:
										goto IL_0339;
									case 84:
										goto IL_0344;
									case 85:
										goto IL_0351;
									case 86:
										goto IL_0362;
									case 87:
										goto IL_037e;
									case 88:
										goto IL_0386;
									case 89:
										goto IL_038d;
									case 92:
										goto IL_039f;
									case 93:
										goto IL_03ab;
									case 94:
										goto IL_03b8;
									case 95:
										goto IL_03c9;
									case 96:
										goto IL_03d2;
									case 90:
									case 91:
									case 97:
									case 98:
										goto IL_03d9;
									case 99:
										goto IL_03e8;
									case 100:
										goto IL_03f4;
									case 101:
										goto IL_0400;
									case 102:
										goto IL_040b;
									case 103:
										goto IL_0418;
									case 104:
										goto IL_0429;
									case 105:
										goto IL_0445;
									case 106:
										goto IL_044d;
									case 107:
										goto IL_0465;
									case 108:
										goto IL_0470;
									case 109:
										goto IL_0487;
									case 110:
										goto IL_04a3;
									case 111:
										goto IL_04c2;
									case 112:
										goto IL_04cf;
									case 113:
										goto IL_04e6;
									case 114:
										goto IL_0502;
									case 115:
										goto IL_0521;
									case 116:
										goto IL_052e;
									case 117:
										goto IL_0552;
									case 118:
										goto IL_0569;
									case 119:
										goto IL_0576;
									case 120:
										goto IL_058d;
									case 121:
										goto IL_05a4;
									case 122:
										goto IL_05c5;
									case 124:
										goto IL_05dc;
									case 125:
										goto IL_05e0;
									case 123:
									case 126:
									case 127:
										goto IL_05e6;
									case 128:
										goto IL_0608;
									case 129:
										goto IL_062d;
									case 130:
										goto IL_063b;
									case 131:
										goto IL_065d;
									case 132:
									case 133:
										goto IL_066b;
									case 134:
										goto IL_068d;
									case 135:
										goto IL_069b;
									case 136:
									case 137:
										goto IL_06a9;
									case 138:
										goto IL_06ce;
									case 141:
										goto IL_06de;
									case 142:
										goto IL_06e5;
									case 139:
									case 140:
									case 143:
									case 144:
										goto IL_06f3;
									case 145:
										goto IL_070c;
									case 146:
										goto IL_0725;
									case 147:
										goto IL_0733;
									case 148:
									case 149:
										goto IL_0741;
									case 150:
										goto IL_0760;
									case 151:
										goto IL_0782;
									case 152:
										goto IL_0792;
									case 153:
										goto IL_07ac;
									case 154:
										goto IL_07cb;
									case 155:
										goto IL_07ed;
									case 156:
										goto IL_07fd;
									case 157:
										goto IL_0808;
									case 158:
										goto IL_0827;
									case 159:
										goto IL_0841;
									case 160:
										goto IL_0860;
									case 161:
										goto IL_0882;
									case 162:
										goto IL_0892;
									case 163:
										goto IL_08b9;
									case 164:
										goto IL_08d3;
									case 165:
										goto IL_08e3;
									case 166:
										goto IL_08fd;
									case 167:
										goto IL_0917;
									case 168:
										goto IL_093b;
									case 170:
										goto IL_0955;
									case 171:
										goto IL_095c;
									case 169:
									case 172:
									case 173:
										goto IL_0965;
									case 174:
										goto IL_098a;
									case 175:
										goto IL_09af;
									case 176:
										goto IL_09bd;
									case 177:
										goto IL_09df;
									case 178:
									case 179:
										goto IL_09ed;
									case 180:
										goto IL_0a0f;
									case 181:
										goto IL_0a1d;
									case 182:
									case 183:
										goto IL_0a2b;
									case 184:
										goto IL_0a50;
									case 187:
										goto IL_0a60;
									case 188:
										goto IL_0a67;
									case 185:
									case 186:
									case 189:
									case 190:
										goto IL_0a75;
									case 191:
										goto IL_0a8e;
									case 192:
										goto IL_0aa7;
									case 193:
										goto IL_0ab5;
									case 194:
									case 195:
										goto IL_0ac3;
									case 196:
										goto IL_0ae2;
									case 197:
										goto IL_0b04;
									case 198:
										goto IL_0b14;
									case 199:
										goto IL_0b2e;
									case 200:
										goto IL_0b4d;
									case 201:
										goto IL_0b6f;
									case 202:
										goto IL_0b7f;
									case 203:
										goto IL_0b99;
									case 204:
										goto IL_0bb8;
									case 205:
										goto IL_0bda;
									case 206:
										goto IL_0bf9;
									case 207:
										goto IL_0c0c;
									case 208:
										goto IL_0c1f;
									case 209:
										goto IL_0c33;
									case 210:
										goto IL_0c46;
									case 211:
										goto IL_0c59;
									case 212:
										goto IL_0c6d;
									case 213:
										goto IL_0c7c;
									case 214:
										goto IL_0c8f;
									case 215:
										goto IL_0ca2;
									case 216:
										goto IL_0cb6;
									case 217:
										goto IL_0cc9;
									case 218:
										goto IL_0cdc;
									case 219:
										goto IL_0cf0;
									case 220:
										goto IL_0d03;
									case 221:
										goto IL_0d16;
									case 222:
										goto IL_0d2a;
									case 223:
										goto IL_0d3d;
									case 224:
										goto IL_0d50;
									case 225:
										goto IL_0d64;
									case 226:
										goto IL_0d77;
									case 227:
										goto end_IL_0000_2;
									case 229:
										num = 229;
										modErrorHandling.ErrorHandler("mainunits55");
										goto case 230;
									case 230:
										num = 230;
										ProjectData.ClearProjectError();
										if (num2 != 0)
										{
											continue;
										}
										throw ProjectData.CreateProjectError(-2146828268);
									default:
										goto end_IL_0000;
									case 228:
									case 231:
										goto end_IL_0000_3;
									}
									break;
								}
								goto default;
							}
							IL_01dc:
							num = 44;
							flag = true;
							goto IL_01e3;
							IL_0009:
							num = 2;
							text2 = string.Empty;
							goto IL_0013;
							IL_0013:
							num = 3;
							@string = string.Empty;
							goto IL_001d;
							IL_001d:
							num = 4;
							string2 = string.Empty;
							goto IL_0027;
							IL_0027:
							num = 5;
							text3 = string.Empty;
							goto IL_0031;
							IL_0031:
							num = 6;
							text4 = string.Empty;
							goto IL_003b;
							IL_003b:
							num = 7;
							text5 = string.Empty;
							goto IL_0045;
							IL_0045:
							num = 8;
							string3 = string.Empty;
							goto IL_004f;
							IL_004f:
							num = 9;
							str = string.Empty;
							goto IL_005a;
							IL_005a:
							num = 10;
							text6 = string.Empty;
							goto IL_0065;
							IL_0065:
							num = 11;
							text7 = string.Empty;
							goto IL_0070;
							IL_0070:
							num = 12;
							str2 = string.Empty;
							goto IL_007b;
							IL_007b:
							num = 13;
							text8 = string.Empty;
							goto IL_0086;
							IL_0086:
							num = 14;
							value = string.Empty;
							goto IL_0090;
							IL_0090:
							num = 15;
							text9 = string.Empty;
							goto IL_009a;
							IL_009a:
							num = 16;
							text10 = string.Empty;
							goto IL_00a4;
							IL_00a4:
							num = 17;
							text11 = string.Empty;
							goto IL_00af;
							IL_00af:
							num = 18;
							text12 = string.Empty;
							goto IL_00ba;
							IL_00ba:
							num = 19;
							str3 = string.Empty;
							goto IL_00c5;
							IL_00c5:
							num = 20;
							str4 = string.Empty;
							goto IL_00d0;
							IL_00d0:
							num = 21;
							str5 = string.Empty;
							goto IL_00db;
							IL_00db:
							num = 22;
							text13 = string.Empty;
							goto IL_00e6;
							IL_00e6:
							num = 23;
							text14 = string.Empty;
							goto IL_00f1;
							IL_00f1:
							num = 24;
							text15 = string.Empty;
							goto IL_00fc;
							IL_00fc:
							num = 25;
							str6 = string.Empty;
							goto IL_0107;
							IL_0107:
							num = 26;
							text16 = string.Empty;
							goto IL_0112;
							IL_0112:
							num = 27;
							str7 = string.Empty;
							goto IL_011d;
							IL_011d:
							num = 28;
							str8 = string.Empty;
							goto IL_0128;
							IL_0128:
							num = 29;
							text17 = string.Empty;
							goto IL_0133;
							IL_0133:
							num = 30;
							faktor1 = false;
							goto IL_013e;
							IL_013e:
							num = 31;
							faktor2 = false;
							goto IL_0149;
							IL_0149:
							num = 32;
							faktor3 = false;
							goto IL_0154;
							IL_0154:
							num = 33;
							faktor4 = false;
							goto IL_015f;
							IL_015f:
							num = 34;
							faktor5 = false;
							goto IL_016a;
							IL_016a:
							num = 35;
							faktor6 = false;
							goto IL_0175;
							IL_0175:
							num = 36;
							text = Strings.Trim(Column.Text);
							goto IL_018a;
							IL_018a:
							num = 37;
							FileSystem.FileOpen(1, mFileToOpen, OpenMode.Input);
							goto IL_019e;
							IL_019e:
							num = 38;
							flag = false;
							goto IL_01e3;
							IL_01e3:
							num = 40;
							if (!(flag | FileSystem.EOF(1)))
							{
								goto IL_01a7;
							}
							goto IL_01f2;
							IL_01f2:
							num = 47;
							flag = false;
							goto IL_01f9;
							IL_01f9:
							num = 48;
							@string = "TRAY LOADING";
							goto IL_0263;
							IL_0263:
							num = 50;
							if (!(flag | FileSystem.EOF(1)))
							{
								goto IL_0206;
							}
							goto IL_0272;
							IL_0272:
							num = 60;
							flag = false;
							goto IL_0279;
							IL_0279:
							num = 61;
							@string = text2;
							goto IL_02b0;
							IL_02b0:
							num = 63;
							if (!(flag | FileSystem.EOF(1)))
							{
								goto IL_0283;
							}
							goto IL_02bf;
							IL_02bf:
							num = 70;
							flag = false;
							goto IL_02c6;
							IL_02c6:
							num = 71;
							@string = Strings.UCase("density");
							goto IL_0312;
							IL_0312:
							num = 73;
							if (!(flag | FileSystem.EOF(1)))
							{
								goto IL_02d8;
							}
							goto IL_0321;
							IL_0321:
							num = 81;
							text3 = FileSystem.LineInput(1);
							goto IL_032d;
							IL_032d:
							num = 82;
							text3 = FileSystem.LineInput(1);
							goto IL_0339;
							IL_0339:
							num = 83;
							@string = " ";
							goto IL_0344;
							IL_0344:
							num = 84;
							text3 = Strings.Trim(text3);
							goto IL_0351;
							IL_0351:
							num = 85;
							num5 = (short)Strings.InStr(text3, @string);
							goto IL_0362;
							IL_0362:
							num = 86;
							text3 = Strings.Trim(Strings.Right(text3, Strings.Len(text3) - num5));
							goto IL_037e;
							IL_037e:
							num = 87;
							text4 = text3;
							goto IL_0386;
							IL_0386:
							num = 88;
							flag = false;
							goto IL_038d;
							IL_038d:
							num = 89;
							@string = Strings.UCase("surface");
							goto IL_03d9;
							IL_03d9:
							num = 91;
							if (!(flag | FileSystem.EOF(1)))
							{
								goto IL_039f;
							}
							goto IL_03e8;
							IL_03e8:
							num = 99;
							text3 = FileSystem.LineInput(1);
							goto IL_03f4;
							IL_03f4:
							num = 100;
							text3 = FileSystem.LineInput(1);
							goto IL_0400;
							IL_0400:
							num = 101;
							@string = " ";
							goto IL_040b;
							IL_040b:
							num = 102;
							text3 = Strings.Trim(text3);
							goto IL_0418;
							IL_0418:
							num = 103;
							num5 = (short)Strings.InStr(text3, @string);
							goto IL_0429;
							IL_0429:
							num = 104;
							text3 = Strings.Trim(Strings.Right(text3, Strings.Len(text3) - num5));
							goto IL_0445;
							IL_0445:
							num = 105;
							text5 = text3;
							goto IL_044d;
							IL_044d:
							num = 106;
							FileSystem.FileClose(1);
							goto IL_0465;
							IL_0465:
							num = 107;
							string3 = "  ";
							goto IL_0470;
							IL_0470:
							num = 108;
							str = Strings.Left(text4, Strings.InStr(text4, string3));
							goto IL_0487;
							IL_0487:
							num = 109;
							str = "[" + Strings.Trim(str) + "]";
							goto IL_04a3;
							IL_04a3:
							num = 110;
							text6 = Strings.Right(text4, Strings.Len(text4) - Strings.InStr(text4, string3));
							goto IL_04c2;
							IL_04c2:
							num = 111;
							text6 = Strings.Trim(text6);
							goto IL_04cf;
							IL_04cf:
							num = 112;
							str2 = Strings.Left(text6, Strings.InStr(text6, string3));
							goto IL_04e6;
							IL_04e6:
							num = 113;
							str2 = "[" + Strings.Trim(str2) + "]";
							goto IL_0502;
							IL_0502:
							num = 114;
							text7 = Strings.Right(text6, Strings.Len(text6) - Strings.InStr(text6, string3));
							goto IL_0521;
							IL_0521:
							num = 115;
							text7 = Strings.Trim(text7);
							goto IL_052e;
							IL_052e:
							num = 116;
							text7 = Strings.Trim(Strings.Right(text7, Strings.Len(text7) - Strings.InStr(text7, string3)));
							goto IL_0552;
							IL_0552:
							num = 117;
							text8 = Strings.Left(text7, Strings.InStr(text7, string3));
							goto IL_0569;
							IL_0569:
							num = 118;
							text8 = Strings.Trim(text8);
							goto IL_0576;
							IL_0576:
							num = 119;
							value = Conversions.ToString(Strings.InStr(text8, "*"));
							goto IL_058d;
							IL_058d:
							num = 120;
							text9 = Conversions.ToString(Strings.InStr(text8, " "));
							goto IL_05a4;
							IL_05a4:
							num = 121;
							if (Conversions.ToBoolean(value) | (Conversions.ToDouble(text9) > 1.0))
							{
								goto IL_05c5;
							}
							goto IL_06de;
							IL_05c5:
							num = 122;
							if (!(Conversions.ToDouble(value) > 1.0))
							{
								goto IL_05dc;
							}
							goto IL_05e6;
							IL_05dc:
							num = 124;
							goto IL_05e0;
							IL_05e0:
							num = 125;
							value = text9;
							goto IL_05e6;
							IL_05e6:
							num = 127;
							text10 = Strings.Left(text8, (int)Math.Round(Conversions.ToDouble(value) - 1.0));
							goto IL_0608;
							IL_0608:
							num = 128;
							text8 = Strings.Right(text8, (int)Math.Round((double)Strings.Len(text8) - Conversions.ToDouble(value)));
							goto IL_062d;
							IL_062d:
							num = 129;
							text10 = Strings.Trim(text10);
							goto IL_063b;
							IL_063b:
							num = 130;
							if ((Strings.Len(text10) == 1) & (Operators.CompareString(text10, "K", TextCompare: false) == 0))
							{
								goto IL_065d;
							}
							goto IL_066b;
							IL_065d:
							num = 131;
							faktor1 = false;
							goto IL_066b;
							IL_066b:
							num = 133;
							if ((Strings.Len(text10) == 1) & (Operators.CompareString(text10, "M", TextCompare: false) == 0))
							{
								goto IL_068d;
							}
							goto IL_06a9;
							IL_068d:
							num = 134;
							faktor1 = false;
							goto IL_069b;
							IL_069b:
							num = 135;
							faktor3 = true;
							goto IL_06a9;
							IL_06a9:
							num = 137;
							if ((Operators.CompareString(Strings.Trim(text8), "KG/HR", TextCompare: false) == 0) & faktor3)
							{
								goto IL_06ce;
							}
							goto IL_06f3;
							IL_06ce:
							num = 138;
							faktor4 = true;
							goto IL_06f3;
							IL_06de:
							num = 141;
							goto IL_06e5;
							IL_06e5:
							num = 142;
							faktor1 = true;
							goto IL_06f3;
							IL_06f3:
							num = 144;
							if (Operators.CompareString(text8, "MMLB/HR", TextCompare: false) == 0)
							{
								goto IL_070c;
							}
							goto IL_0741;
							IL_070c:
							num = 145;
							text8 = Strings.Right(text8, Strings.Len(text8) - 2);
							goto IL_0725;
							IL_0725:
							num = 146;
							faktor1 = false;
							goto IL_0733;
							IL_0733:
							num = 147;
							faktor4 = true;
							goto IL_0741;
							IL_0741:
							num = 149;
							text8 = "[" + Strings.Trim(text8) + "]";
							goto IL_0760;
							IL_0760:
							num = 150;
							text11 = Strings.Right(text7, Strings.Len(text7) - Strings.InStr(text7, string3));
							goto IL_0782;
							IL_0782:
							num = 151;
							text11 = Strings.Trim(text11);
							goto IL_0792;
							IL_0792:
							num = 152;
							str3 = Strings.Left(text11, Strings.InStr(text11, string3));
							goto IL_07ac;
							IL_07ac:
							num = 153;
							str3 = "[" + Strings.Trim(str3) + "]";
							goto IL_07cb;
							IL_07cb:
							num = 154;
							text12 = Strings.Right(text11, Strings.Len(text11) - Strings.InStr(text11, string3));
							goto IL_07ed;
							IL_07ed:
							num = 155;
							text12 = Strings.Trim(text12);
							goto IL_07fd;
							IL_07fd:
							num = 156;
							str4 = text12;
							goto IL_0808;
							IL_0808:
							num = 157;
							str4 = "[" + Strings.Trim(str4) + "]";
							goto IL_0827;
							IL_0827:
							num = 158;
							str5 = Strings.Left(text5, Strings.InStr(text5, string3));
							goto IL_0841;
							IL_0841:
							num = 159;
							str5 = "[" + Strings.Trim(str5) + "]";
							goto IL_0860;
							IL_0860:
							num = 160;
							text13 = Strings.Right(text5, Strings.Len(text5) - Strings.InStr(text5, string3));
							goto IL_0882;
							IL_0882:
							num = 161;
							text13 = Strings.Trim(text13);
							goto IL_0892;
							IL_0892:
							num = 162;
							text13 = Strings.Trim(Strings.Right(text13, Strings.Len(text13) - Strings.InStr(text13, string3)));
							goto IL_08b9;
							IL_08b9:
							num = 163;
							text14 = Strings.Left(text13, Strings.InStr(text13, string3));
							goto IL_08d3;
							IL_08d3:
							num = 164;
							text14 = Strings.Trim(text14);
							goto IL_08e3;
							IL_08e3:
							num = 165;
							value = Conversions.ToString(Strings.InStr(text14, "*"));
							goto IL_08fd;
							IL_08fd:
							num = 166;
							text9 = Conversions.ToString(Strings.InStr(text14, " "));
							goto IL_0917;
							IL_0917:
							num = 167;
							if (Conversions.ToBoolean(value) | (Conversions.ToDouble(text9) > 1.0))
							{
								goto IL_093b;
							}
							goto IL_0a60;
							IL_093b:
							num = 168;
							if (!(Conversions.ToDouble(value) > 1.0))
							{
								goto IL_0955;
							}
							goto IL_0965;
							IL_0955:
							num = 170;
							goto IL_095c;
							IL_095c:
							num = 171;
							value = text9;
							goto IL_0965;
							IL_0965:
							num = 173;
							text10 = Strings.Left(text14, (int)Math.Round(Conversions.ToDouble(value) - 1.0));
							goto IL_098a;
							IL_098a:
							num = 174;
							text14 = Strings.Right(text14, (int)Math.Round((double)Strings.Len(text14) - Conversions.ToDouble(value)));
							goto IL_09af;
							IL_09af:
							num = 175;
							text10 = Strings.Trim(text10);
							goto IL_09bd;
							IL_09bd:
							num = 176;
							if ((Strings.Len(text10) == 1) & (Operators.CompareString(text10, "K", TextCompare: false) == 0))
							{
								goto IL_09df;
							}
							goto IL_09ed;
							IL_09df:
							num = 177;
							faktor2 = false;
							goto IL_09ed;
							IL_09ed:
							num = 179;
							if ((Strings.Len(text10) == 1) & (Operators.CompareString(text10, "M", TextCompare: false) == 0))
							{
								goto IL_0a0f;
							}
							goto IL_0a2b;
							IL_0a0f:
							num = 180;
							faktor2 = false;
							goto IL_0a1d;
							IL_0a1d:
							num = 181;
							faktor5 = true;
							goto IL_0a2b;
							IL_0a2b:
							num = 183;
							if ((Operators.CompareString(Strings.Trim(text14), "KG/HR", TextCompare: false) == 0) & faktor5)
							{
								goto IL_0a50;
							}
							goto IL_0a75;
							IL_0a50:
							num = 184;
							faktor6 = true;
							goto IL_0a75;
							IL_0a60:
							num = 187;
							goto IL_0a67;
							IL_0a67:
							num = 188;
							faktor2 = true;
							goto IL_0a75;
							IL_0a75:
							num = 190;
							if (Operators.CompareString(text14, "MMLB/HR", TextCompare: false) == 0)
							{
								goto IL_0a8e;
							}
							goto IL_0ac3;
							IL_0a8e:
							num = 191;
							text14 = Strings.Right(text14, Strings.Len(text14) - 2);
							goto IL_0aa7;
							IL_0aa7:
							num = 192;
							faktor2 = false;
							goto IL_0ab5;
							IL_0ab5:
							num = 193;
							faktor6 = true;
							goto IL_0ac3;
							IL_0ac3:
							num = 195;
							text14 = "[" + Strings.Trim(text14) + "]";
							goto IL_0ae2;
							IL_0ae2:
							num = 196;
							text15 = Strings.Right(text13, Strings.Len(text13) - Strings.InStr(text13, string3));
							goto IL_0b04;
							IL_0b04:
							num = 197;
							text15 = Strings.Trim(text15);
							goto IL_0b14;
							IL_0b14:
							num = 198;
							str6 = Strings.Left(text15, Strings.InStr(text15, string3));
							goto IL_0b2e;
							IL_0b2e:
							num = 199;
							str6 = "[" + Strings.Trim(str6) + "]";
							goto IL_0b4d;
							IL_0b4d:
							num = 200;
							text16 = Strings.Right(text15, Strings.Len(text15) - Strings.InStr(text15, string3));
							goto IL_0b6f;
							IL_0b6f:
							num = 201;
							text16 = Strings.Trim(text16);
							goto IL_0b7f;
							IL_0b7f:
							num = 202;
							str7 = Strings.Left(text16, Strings.InStr(text16, string3));
							goto IL_0b99;
							IL_0b99:
							num = 203;
							str7 = "[" + Strings.Trim(str7) + "]";
							goto IL_0bb8;
							IL_0bb8:
							num = 204;
							str8 = Strings.Right(text16, Strings.Len(text16) - Strings.InStr(text16, string3));
							goto IL_0bda;
							IL_0bda:
							num = 205;
							text17 = "[" + Strings.Trim(str8) + "]";
							goto IL_0bf9;
							IL_0bf9:
							num = 206;
							Grid1.WrapperCol = 1;
							goto IL_0c0c;
							IL_0c0c:
							num = 207;
							Grid1.WrapperRow = 0;
							goto IL_0c1f;
							IL_0c1f:
							num = 208;
							Grid1.Text = str3;
							goto IL_0c33;
							IL_0c33:
							num = 209;
							Grid1.WrapperCol = 2;
							goto IL_0c46;
							IL_0c46:
							num = 210;
							Grid1.WrapperRow = 0;
							goto IL_0c59;
							IL_0c59:
							num = 211;
							Grid1.Text = text8;
							goto IL_0c6d;
							IL_0c6d:
							num = 212;
							text_unit = text8;
							goto IL_0c7c;
							IL_0c7c:
							num = 213;
							Grid1.WrapperCol = 3;
							goto IL_0c8f;
							IL_0c8f:
							num = 214;
							Grid1.WrapperRow = 0;
							goto IL_0ca2;
							IL_0ca2:
							num = 215;
							Grid1.Text = str6;
							goto IL_0cb6;
							IL_0cb6:
							num = 216;
							Grid1.WrapperCol = 4;
							goto IL_0cc9;
							IL_0cc9:
							num = 217;
							Grid1.WrapperRow = 0;
							goto IL_0cdc;
							IL_0cdc:
							num = 218;
							Grid1.Text = text14;
							goto IL_0cf0;
							IL_0cf0:
							num = 219;
							Grid1.WrapperCol = 5;
							goto IL_0d03;
							IL_0d03:
							num = 220;
							Grid1.WrapperRow = 0;
							goto IL_0d16;
							IL_0d16:
							num = 221;
							Grid1.Text = str7;
							goto IL_0d2a;
							IL_0d2a:
							num = 222;
							Grid1.WrapperCol = 6;
							goto IL_0d3d;
							IL_0d3d:
							num = 223;
							Grid1.WrapperRow = 0;
							goto IL_0d50;
							IL_0d50:
							num = 224;
							Grid1.Text = str4;
							goto IL_0d64;
							IL_0d64:
							num = 225;
							Grid1.WrapperCol = 7;
							goto IL_0d77;
							IL_0d77:
							num = 226;
							Grid1.WrapperRow = 0;
							break;
							IL_039f:
							num = 92;
							text3 = FileSystem.LineInput(1);
							goto IL_03ab;
							IL_03ab:
							num = 93;
							text3 = Strings.UCase(text3);
							goto IL_03b8;
							IL_03b8:
							num = 94;
							num5 = (short)Strings.InStr(text3, @string);
							goto IL_03c9;
							IL_03c9:
							num = 95;
							if (num5 >= 1)
							{
								goto IL_03d2;
							}
							goto IL_03d9;
							IL_03d2:
							num = 96;
							flag = true;
							goto IL_03d9;
							IL_02d8:
							num = 74;
							text3 = FileSystem.LineInput(1);
							goto IL_02e4;
							IL_02e4:
							num = 75;
							text3 = Strings.UCase(text3);
							goto IL_02f1;
							IL_02f1:
							num = 76;
							num5 = (short)Strings.InStr(text3, @string);
							goto IL_0302;
							IL_0302:
							num = 77;
							if (num5 >= 1)
							{
								goto IL_030b;
							}
							goto IL_0312;
							IL_030b:
							num = 78;
							flag = true;
							goto IL_0312;
							IL_0283:
							num = 64;
							string2 = FileSystem.LineInput(1);
							goto IL_028f;
							IL_028f:
							num = 65;
							num5 = (short)Strings.InStr(string2, text2);
							goto IL_02a0;
							IL_02a0:
							num = 66;
							if (num5 >= 1)
							{
								goto IL_02a9;
							}
							goto IL_02b0;
							IL_02a9:
							num = 67;
							flag = true;
							goto IL_02b0;
							IL_0206:
							num = 51;
							text2 = FileSystem.LineInput(1);
							goto IL_0212;
							IL_0212:
							num = 52;
							num5 = (short)Strings.InStr(text2, @string);
							goto IL_0223;
							IL_0223:
							num = 53;
							if (num5 >= 1)
							{
								goto IL_022c;
							}
							goto IL_0263;
							IL_022c:
							num = 54;
							text2 = Strings.Left(text2, num5 - 1);
							goto IL_023d;
							IL_023d:
							num = 55;
							text2 = Strings.Trim(text2);
							goto IL_024a;
							IL_024a:
							num = 56;
							text2 = "PAGE P-" + text2;
							goto IL_025c;
							IL_025c:
							num = 57;
							flag = true;
							goto IL_0263;
							IL_01a7:
							num = 41;
							text2 = FileSystem.LineInput(1);
							goto IL_01b3;
							IL_01b3:
							num = 42;
							text2 = Strings.Trim(text2);
							goto IL_01c0;
							IL_01c0:
							num = 43;
							if (Operators.CompareString(Strings.Mid(text2, 1, Strings.Len(text)), text, TextCompare: false) == 0)
							{
								goto IL_01dc;
							}
							goto IL_01e3;
							end_IL_0000_2:
							break;
						}
						num = 227;
						Grid1.Text = text17;
						break;
					}
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 4482;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		private void frmImport_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (e.CloseReason == CloseReason.MdiFormClosing)
			{
				e.Cancel = true;
			}
		}
	}
}
