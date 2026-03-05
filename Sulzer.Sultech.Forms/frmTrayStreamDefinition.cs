using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility.VB6;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Forms
{
	[DesignerGenerated]
	public class frmTrayStreamDefinition : Form
	{
		private enum eEditMode
		{
			emAdd,
			emEdit
		}

		private IContainer components;

		public ToolTip ToolTip1;

		[AccessedThroughProperty("txtElevation")]
		private Label _txtElevation;

		[AccessedThroughProperty("txtTraySpacing")]
		private Label _txtTraySpacing;

		[AccessedThroughProperty("txtDiameter")]
		private Label _txtDiameter;

		[AccessedThroughProperty("lblDiameter")]
		private Label _lblDiameter;

		[AccessedThroughProperty("lblTraySpacing")]
		private Label _lblTraySpacing;

		[AccessedThroughProperty("lblElevation")]
		private Label _lblElevation;

		[AccessedThroughProperty("fraCommon")]
		private GroupBox _fraCommon;

		[AccessedThroughProperty("cboDrawOffGasType")]
		private ComboBox _cboDrawOffGasType;

		[AccessedThroughProperty("txtGasDrawOffRate")]
		private TextBox _txtGasDrawOffRate;

		[AccessedThroughProperty("txtGasDrawOffDensity")]
		private TextBox _txtGasDrawOffDensity;

		[AccessedThroughProperty("lblDrawOffGasType")]
		private Label _lblDrawOffGasType;

		[AccessedThroughProperty("lblGasDrawOffDensity")]
		private Label _lblGasDrawOffDensity;

		[AccessedThroughProperty("lblGasDrawOffRate")]
		private Label _lblGasDrawOffRate;

		[AccessedThroughProperty("fraGasDrawoff")]
		private GroupBox _fraGasDrawoff;

		[AccessedThroughProperty("cboDrawOffLiquidType")]
		private ComboBox _cboDrawOffLiquidType;

		[AccessedThroughProperty("txtLiquidDrawOffRate")]
		private TextBox _txtLiquidDrawOffRate;

		[AccessedThroughProperty("txtLiquidDrawOffDensity")]
		private TextBox _txtLiquidDrawOffDensity;

		[AccessedThroughProperty("lblDrawOffLiquidType")]
		private Label _lblDrawOffLiquidType;

		[AccessedThroughProperty("lblLiquidDrawOffRate")]
		private Label _lblLiquidDrawOffRate;

		[AccessedThroughProperty("lblLiquidDrawOffDensity")]
		private Label _lblLiquidDrawOffDensity;

		[AccessedThroughProperty("fraLiquidDrawoff")]
		private GroupBox _fraLiquidDrawoff;

		[AccessedThroughProperty("chkMixedFeed")]
		private CheckBox _chkMixedFeed;

		[AccessedThroughProperty("cboFeedGasType")]
		private ComboBox _cboFeedGasType;

		[AccessedThroughProperty("txtGasFeedDensity")]
		private TextBox _txtGasFeedDensity;

		[AccessedThroughProperty("txtGasFeedRate")]
		private TextBox _txtGasFeedRate;

		[AccessedThroughProperty("lblFeedGasType")]
		private Label _lblFeedGasType;

		[AccessedThroughProperty("lblGasFeedRate")]
		private Label _lblGasFeedRate;

		[AccessedThroughProperty("lblGasFeedDensity")]
		private Label _lblGasFeedDensity;

		[AccessedThroughProperty("fraFeedGas")]
		private GroupBox _fraFeedGas;

		[AccessedThroughProperty("txtExistingNozzlePosition")]
		private TextBox _txtExistingNozzlePosition;

		[AccessedThroughProperty("cmdSetDefaultLiquidFeedType")]
		private Button _cmdSetDefaultLiquidFeedType;

		[AccessedThroughProperty("cmdChangeToGasFeed")]
		private Button _cmdChangeToGasFeed;

		[AccessedThroughProperty("cmdCalculateGasFraction")]
		private Button _cmdCalculateGasFraction;

		[AccessedThroughProperty("txtMassFractionOfFlashToTotalVapour")]
		private TextBox _txtMassFractionOfFlashToTotalVapour;

		[AccessedThroughProperty("cboFlashSystem")]
		private ComboBox _cboFlashSystem;

		[AccessedThroughProperty("lblLiquidFeedFlash")]
		private Label _lblLiquidFeedFlash;

		[AccessedThroughProperty("lblFeedLiquidFlashSystem")]
		private Label _lblFeedLiquidFlashSystem;

		[AccessedThroughProperty("fraFlash")]
		private GroupBox _fraFlash;

		[AccessedThroughProperty("chkSuperheatedLiquidFeed")]
		private CheckBox _chkSuperheatedLiquidFeed;

		[AccessedThroughProperty("cboFeedLiquidType")]
		private ComboBox _cboFeedLiquidType;

		[AccessedThroughProperty("txtLiquidFeedDensity")]
		private TextBox _txtLiquidFeedDensity;

		[AccessedThroughProperty("txtLiquidFeedRate")]
		private TextBox _txtLiquidFeedRate;

		[AccessedThroughProperty("lblFeedLiquidType")]
		private Label _lblFeedLiquidType;

		[AccessedThroughProperty("lblLiquidFeedDensity")]
		private Label _lblLiquidFeedDensity;

		[AccessedThroughProperty("lblLiquidFeedRate")]
		private Label _lblLiquidFeedRate;

		[AccessedThroughProperty("fraFeedLiquid")]
		private GroupBox _fraFeedLiquid;

		[AccessedThroughProperty("cmdCancel")]
		private Button _cmdCancel;

		[AccessedThroughProperty("cmdOk")]
		private Button _cmdOk;

		[AccessedThroughProperty("cboStreamType")]
		private ComboBox _cboStreamType;

		[AccessedThroughProperty("cboPosition")]
		private ComboBox _cboPosition;

		[AccessedThroughProperty("chkExistingNozzle")]
		private CheckBox _chkExistingNozzle;

		[AccessedThroughProperty("lblStreamType")]
		private Label _lblStreamType;

		[AccessedThroughProperty("lblPosition")]
		private Label _lblPosition;

		[AccessedThroughProperty("lblExistingNozzlePosition")]
		private Label _lblExistingNozzlePosition;

		[AccessedThroughProperty("epError")]
		private ErrorProvider _epError;

		[AccessedThroughProperty("epWarning")]
		private ErrorProvider _epWarning;

		[AccessedThroughProperty("HelpProvider")]
		private HelpProvider _HelpProvider;

		private CTraySpacingController mTraySpacingController;

		private CTraySpacing mCurrentTraySpacing;

		private CIntegerGuiValue mPositionGui;

		private CGUIValue mExistingNozzleGuiPositionGui;

		private CBoolGuiValue mExistingNozzleGui;

		[AccessedThroughProperty("mElevationGui")]
		private CGUIValue _mElevationGui;

		[AccessedThroughProperty("mDiameterGui")]
		private CGUIValue _mDiameterGui;

		[AccessedThroughProperty("mTraySpacingGui")]
		private CGUIValue _mTraySpacingGui;

		[AccessedThroughProperty("mFeedGasTypeGui")]
		private CStringGuiValue _mFeedGasTypeGui;

		[AccessedThroughProperty("mFeedLiquidTypeGui")]
		private CStringGuiValue _mFeedLiquidTypeGui;

		[AccessedThroughProperty("mDrawoffGasTypeGui")]
		private CStringGuiValue _mDrawoffGasTypeGui;

		[AccessedThroughProperty("mDrawoffLiquidTypeGui")]
		private CStringGuiValue _mDrawoffLiquidTypeGui;

		private CGUIValue mLiquidFeedRateGui;

		private CGUIValue mGasFeedRateGui;

		private CGUIValue mLiquidDrawoffRateGui;

		private CGUIValue mGasDrawOffRateGui;

		private CGUIValue mLiquidFeedDensityGui;

		private CGUIValue mGasFeedDensityGui;

		private CGUIValue mLiquidDrawOffDensityGui;

		private CGUIValue mGasDrawoffDensityGui;

		private CBoolGuiValue mSuperHeatedLiquidFeedGui;

		private CGUIValue mMassPercentOfFlashToTotalVapour;

		private CBoolGuiValue mMixedGasFeedGui;

		private IErrorHandlerStrategy mErrorHandler;

		private eEditMode mMode;

		private bool mInitializing;

		public virtual Label txtElevation
		{
			get
			{
				return _txtElevation;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtElevation = value;
			}
		}

		public virtual Label txtTraySpacing
		{
			get
			{
				return _txtTraySpacing;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtTraySpacing = value;
			}
		}

		public virtual Label txtDiameter
		{
			get
			{
				return _txtDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_txtDiameter = value;
			}
		}

		public virtual Label lblDiameter
		{
			get
			{
				return _lblDiameter;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDiameter = value;
			}
		}

		public virtual Label lblTraySpacing
		{
			get
			{
				return _lblTraySpacing;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblTraySpacing = value;
			}
		}

		public virtual Label lblElevation
		{
			get
			{
				return _lblElevation;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblElevation = value;
			}
		}

		public virtual GroupBox fraCommon
		{
			get
			{
				return _fraCommon;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraCommon = value;
			}
		}

		public virtual ComboBox cboDrawOffGasType
		{
			get
			{
				return _cboDrawOffGasType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cboDrawOffGasType_Leave;
				if (_cboDrawOffGasType != null)
				{
					_cboDrawOffGasType.Leave -= value2;
				}
				_cboDrawOffGasType = value;
				if (_cboDrawOffGasType != null)
				{
					_cboDrawOffGasType.Leave += value2;
				}
			}
		}

		public virtual TextBox txtGasDrawOffRate
		{
			get
			{
				return _txtGasDrawOffRate;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtGasDrawOffRate_Leave;
				if (_txtGasDrawOffRate != null)
				{
					_txtGasDrawOffRate.Leave -= value2;
				}
				_txtGasDrawOffRate = value;
				if (_txtGasDrawOffRate != null)
				{
					_txtGasDrawOffRate.Leave += value2;
				}
			}
		}

		public virtual TextBox txtGasDrawOffDensity
		{
			get
			{
				return _txtGasDrawOffDensity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtGasDrawOffDensity_Leave;
				if (_txtGasDrawOffDensity != null)
				{
					_txtGasDrawOffDensity.Leave -= value2;
				}
				_txtGasDrawOffDensity = value;
				if (_txtGasDrawOffDensity != null)
				{
					_txtGasDrawOffDensity.Leave += value2;
				}
			}
		}

		public virtual Label lblDrawOffGasType
		{
			get
			{
				return _lblDrawOffGasType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDrawOffGasType = value;
			}
		}

		public virtual Label lblGasDrawOffDensity
		{
			get
			{
				return _lblGasDrawOffDensity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblGasDrawOffDensity = value;
			}
		}

		public virtual Label lblGasDrawOffRate
		{
			get
			{
				return _lblGasDrawOffRate;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblGasDrawOffRate = value;
			}
		}

		public virtual GroupBox fraGasDrawoff
		{
			get
			{
				return _fraGasDrawoff;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraGasDrawoff = value;
			}
		}

		public virtual ComboBox cboDrawOffLiquidType
		{
			get
			{
				return _cboDrawOffLiquidType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cboDrawOffLiquidType_Leave;
				if (_cboDrawOffLiquidType != null)
				{
					_cboDrawOffLiquidType.Leave -= value2;
				}
				_cboDrawOffLiquidType = value;
				if (_cboDrawOffLiquidType != null)
				{
					_cboDrawOffLiquidType.Leave += value2;
				}
			}
		}

		public virtual TextBox txtLiquidDrawOffRate
		{
			get
			{
				return _txtLiquidDrawOffRate;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtLiquidDrawOffRate_Leave;
				if (_txtLiquidDrawOffRate != null)
				{
					_txtLiquidDrawOffRate.Leave -= value2;
				}
				_txtLiquidDrawOffRate = value;
				if (_txtLiquidDrawOffRate != null)
				{
					_txtLiquidDrawOffRate.Leave += value2;
				}
			}
		}

		public virtual TextBox txtLiquidDrawOffDensity
		{
			get
			{
				return _txtLiquidDrawOffDensity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtLiquidDrawOffDensity_Leave;
				if (_txtLiquidDrawOffDensity != null)
				{
					_txtLiquidDrawOffDensity.Leave -= value2;
				}
				_txtLiquidDrawOffDensity = value;
				if (_txtLiquidDrawOffDensity != null)
				{
					_txtLiquidDrawOffDensity.Leave += value2;
				}
			}
		}

		public virtual Label lblDrawOffLiquidType
		{
			get
			{
				return _lblDrawOffLiquidType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblDrawOffLiquidType = value;
			}
		}

		public virtual Label lblLiquidDrawOffRate
		{
			get
			{
				return _lblLiquidDrawOffRate;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblLiquidDrawOffRate = value;
			}
		}

		public virtual Label lblLiquidDrawOffDensity
		{
			get
			{
				return _lblLiquidDrawOffDensity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblLiquidDrawOffDensity = value;
			}
		}

		public virtual GroupBox fraLiquidDrawoff
		{
			get
			{
				return _fraLiquidDrawoff;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraLiquidDrawoff = value;
			}
		}

		public virtual CheckBox chkMixedFeed
		{
			get
			{
				return _chkMixedFeed;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkMixedFeed = value;
			}
		}

		public virtual ComboBox cboFeedGasType
		{
			get
			{
				return _cboFeedGasType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cboFeedGasType_Leave;
				if (_cboFeedGasType != null)
				{
					_cboFeedGasType.Leave -= value2;
				}
				_cboFeedGasType = value;
				if (_cboFeedGasType != null)
				{
					_cboFeedGasType.Leave += value2;
				}
			}
		}

		public virtual TextBox txtGasFeedDensity
		{
			get
			{
				return _txtGasFeedDensity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtGasFeedDensity_Leave;
				if (_txtGasFeedDensity != null)
				{
					_txtGasFeedDensity.Leave -= value2;
				}
				_txtGasFeedDensity = value;
				if (_txtGasFeedDensity != null)
				{
					_txtGasFeedDensity.Leave += value2;
				}
			}
		}

		public virtual TextBox txtGasFeedRate
		{
			get
			{
				return _txtGasFeedRate;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtGasFeedRate_Leave;
				if (_txtGasFeedRate != null)
				{
					_txtGasFeedRate.Leave -= value2;
				}
				_txtGasFeedRate = value;
				if (_txtGasFeedRate != null)
				{
					_txtGasFeedRate.Leave += value2;
				}
			}
		}

		public virtual Label lblFeedGasType
		{
			get
			{
				return _lblFeedGasType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblFeedGasType = value;
			}
		}

		public virtual Label lblGasFeedRate
		{
			get
			{
				return _lblGasFeedRate;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblGasFeedRate = value;
			}
		}

		public virtual Label lblGasFeedDensity
		{
			get
			{
				return _lblGasFeedDensity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblGasFeedDensity = value;
			}
		}

		public virtual GroupBox fraFeedGas
		{
			get
			{
				return _fraFeedGas;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraFeedGas = value;
			}
		}

		public virtual TextBox txtExistingNozzlePosition
		{
			get
			{
				return _txtExistingNozzlePosition;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtExistingNozzlePosition_Leave;
				if (_txtExistingNozzlePosition != null)
				{
					_txtExistingNozzlePosition.Leave -= value2;
				}
				_txtExistingNozzlePosition = value;
				if (_txtExistingNozzlePosition != null)
				{
					_txtExistingNozzlePosition.Leave += value2;
				}
			}
		}

		public virtual Button cmdSetDefaultLiquidFeedType
		{
			get
			{
				return _cmdSetDefaultLiquidFeedType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdSetDefaultLiquidFeedType_Click;
				if (_cmdSetDefaultLiquidFeedType != null)
				{
					_cmdSetDefaultLiquidFeedType.Click -= value2;
				}
				_cmdSetDefaultLiquidFeedType = value;
				if (_cmdSetDefaultLiquidFeedType != null)
				{
					_cmdSetDefaultLiquidFeedType.Click += value2;
				}
			}
		}

		public virtual Button cmdChangeToGasFeed
		{
			get
			{
				return _cmdChangeToGasFeed;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdChangeToGasFeed_Click;
				if (_cmdChangeToGasFeed != null)
				{
					_cmdChangeToGasFeed.Click -= value2;
				}
				_cmdChangeToGasFeed = value;
				if (_cmdChangeToGasFeed != null)
				{
					_cmdChangeToGasFeed.Click += value2;
				}
			}
		}

		public virtual Button cmdCalculateGasFraction
		{
			get
			{
				return _cmdCalculateGasFraction;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdCalculateGasFraction_Click;
				if (_cmdCalculateGasFraction != null)
				{
					_cmdCalculateGasFraction.Click -= value2;
				}
				_cmdCalculateGasFraction = value;
				if (_cmdCalculateGasFraction != null)
				{
					_cmdCalculateGasFraction.Click += value2;
				}
			}
		}

		public virtual TextBox txtMassFractionOfFlashToTotalVapour
		{
			get
			{
				return _txtMassFractionOfFlashToTotalVapour;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtMassFractionOfFlashToTotalVapour_Leave;
				if (_txtMassFractionOfFlashToTotalVapour != null)
				{
					_txtMassFractionOfFlashToTotalVapour.Leave -= value2;
				}
				_txtMassFractionOfFlashToTotalVapour = value;
				if (_txtMassFractionOfFlashToTotalVapour != null)
				{
					_txtMassFractionOfFlashToTotalVapour.Leave += value2;
				}
			}
		}

		public virtual ComboBox cboFlashSystem
		{
			get
			{
				return _cboFlashSystem;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cboFlashSystem = value;
			}
		}

		public virtual Label lblLiquidFeedFlash
		{
			get
			{
				return _lblLiquidFeedFlash;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblLiquidFeedFlash = value;
			}
		}

		public virtual Label lblFeedLiquidFlashSystem
		{
			get
			{
				return _lblFeedLiquidFlashSystem;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblFeedLiquidFlashSystem = value;
			}
		}

		public virtual GroupBox fraFlash
		{
			get
			{
				return _fraFlash;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraFlash = value;
			}
		}

		public virtual CheckBox chkSuperheatedLiquidFeed
		{
			get
			{
				return _chkSuperheatedLiquidFeed;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkSuperheatedLiquidFeed = value;
			}
		}

		public virtual ComboBox cboFeedLiquidType
		{
			get
			{
				return _cboFeedLiquidType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cboFeedLiquidType_Leave;
				if (_cboFeedLiquidType != null)
				{
					_cboFeedLiquidType.Leave -= value2;
				}
				_cboFeedLiquidType = value;
				if (_cboFeedLiquidType != null)
				{
					_cboFeedLiquidType.Leave += value2;
				}
			}
		}

		public virtual TextBox txtLiquidFeedDensity
		{
			get
			{
				return _txtLiquidFeedDensity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtLiquidFeedDensity_Leave;
				if (_txtLiquidFeedDensity != null)
				{
					_txtLiquidFeedDensity.Leave -= value2;
				}
				_txtLiquidFeedDensity = value;
				if (_txtLiquidFeedDensity != null)
				{
					_txtLiquidFeedDensity.Leave += value2;
				}
			}
		}

		public virtual TextBox txtLiquidFeedRate
		{
			get
			{
				return _txtLiquidFeedRate;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = txtLiquidFeedRate_Leave;
				if (_txtLiquidFeedRate != null)
				{
					_txtLiquidFeedRate.Leave -= value2;
				}
				_txtLiquidFeedRate = value;
				if (_txtLiquidFeedRate != null)
				{
					_txtLiquidFeedRate.Leave += value2;
				}
			}
		}

		public virtual Label lblFeedLiquidType
		{
			get
			{
				return _lblFeedLiquidType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblFeedLiquidType = value;
			}
		}

		public virtual Label lblLiquidFeedDensity
		{
			get
			{
				return _lblLiquidFeedDensity;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblLiquidFeedDensity = value;
			}
		}

		public virtual Label lblLiquidFeedRate
		{
			get
			{
				return _lblLiquidFeedRate;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblLiquidFeedRate = value;
			}
		}

		public virtual GroupBox fraFeedLiquid
		{
			get
			{
				return _fraFeedLiquid;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_fraFeedLiquid = value;
			}
		}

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

		public virtual Button cmdOk
		{
			get
			{
				return _cmdOk;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cmdOk_Click;
				if (_cmdOk != null)
				{
					_cmdOk.Click -= value2;
				}
				_cmdOk = value;
				if (_cmdOk != null)
				{
					_cmdOk.Click += value2;
				}
			}
		}

		public virtual ComboBox cboStreamType
		{
			get
			{
				return _cboStreamType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cboStreamType_SelectedIndexChanged;
				if (_cboStreamType != null)
				{
					_cboStreamType.SelectedIndexChanged -= value2;
				}
				_cboStreamType = value;
				if (_cboStreamType != null)
				{
					_cboStreamType.SelectedIndexChanged += value2;
				}
			}
		}

		public virtual ComboBox cboPosition
		{
			get
			{
				return _cboPosition;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = cboPosition_SelectedIndexChanged;
				if (_cboPosition != null)
				{
					_cboPosition.SelectedIndexChanged -= value2;
				}
				_cboPosition = value;
				if (_cboPosition != null)
				{
					_cboPosition.SelectedIndexChanged += value2;
				}
			}
		}

		public virtual CheckBox chkExistingNozzle
		{
			get
			{
				return _chkExistingNozzle;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkExistingNozzle = value;
			}
		}

		public virtual Label lblStreamType
		{
			get
			{
				return _lblStreamType;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblStreamType = value;
			}
		}

		public virtual Label lblPosition
		{
			get
			{
				return _lblPosition;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblPosition = value;
			}
		}

		public virtual Label lblExistingNozzlePosition
		{
			get
			{
				return _lblExistingNozzlePosition;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_lblExistingNozzlePosition = value;
			}
		}

		internal virtual ErrorProvider epError
		{
			get
			{
				return _epError;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_epError = value;
			}
		}

		internal virtual ErrorProvider epWarning
		{
			get
			{
				return _epWarning;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_epWarning = value;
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

		private virtual CGUIValue mElevationGui
		{
			get
			{
				return _mElevationGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CGUIValue.CalculationRequiredEventHandler obj = mElevationGui_CalculationRequired;
				if (_mElevationGui != null)
				{
					_mElevationGui.CalculationRequired -= obj;
				}
				_mElevationGui = value;
				if (_mElevationGui != null)
				{
					_mElevationGui.CalculationRequired += obj;
				}
			}
		}

		private virtual CGUIValue mDiameterGui
		{
			get
			{
				return _mDiameterGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CGUIValue.CalculationRequiredEventHandler obj = mDiameterGui_CalculationRequired;
				if (_mDiameterGui != null)
				{
					_mDiameterGui.CalculationRequired -= obj;
				}
				_mDiameterGui = value;
				if (_mDiameterGui != null)
				{
					_mDiameterGui.CalculationRequired += obj;
				}
			}
		}

		private virtual CGUIValue mTraySpacingGui
		{
			get
			{
				return _mTraySpacingGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CGUIValue.CalculationRequiredEventHandler obj = mTraySpacingGui_CalculationRequired;
				if (_mTraySpacingGui != null)
				{
					_mTraySpacingGui.CalculationRequired -= obj;
				}
				_mTraySpacingGui = value;
				if (_mTraySpacingGui != null)
				{
					_mTraySpacingGui.CalculationRequired += obj;
				}
			}
		}

		private virtual CStringGuiValue mFeedGasTypeGui
		{
			get
			{
				return _mFeedGasTypeGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CStringGuiValue.ClickEventHandler obj = mFeedGasTypeGui_Click;
				if (_mFeedGasTypeGui != null)
				{
					_mFeedGasTypeGui.Click -= obj;
				}
				_mFeedGasTypeGui = value;
				if (_mFeedGasTypeGui != null)
				{
					_mFeedGasTypeGui.Click += obj;
				}
			}
		}

		private virtual CStringGuiValue mFeedLiquidTypeGui
		{
			get
			{
				return _mFeedLiquidTypeGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CStringGuiValue.ClickEventHandler obj = mFeedLiquidTypeGui_Click;
				if (_mFeedLiquidTypeGui != null)
				{
					_mFeedLiquidTypeGui.Click -= obj;
				}
				_mFeedLiquidTypeGui = value;
				if (_mFeedLiquidTypeGui != null)
				{
					_mFeedLiquidTypeGui.Click += obj;
				}
			}
		}

		private virtual CStringGuiValue mDrawoffGasTypeGui
		{
			get
			{
				return _mDrawoffGasTypeGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CStringGuiValue.ClickEventHandler obj = mDrawoffGasTypeGui_Click;
				if (_mDrawoffGasTypeGui != null)
				{
					_mDrawoffGasTypeGui.Click -= obj;
				}
				_mDrawoffGasTypeGui = value;
				if (_mDrawoffGasTypeGui != null)
				{
					_mDrawoffGasTypeGui.Click += obj;
				}
			}
		}

		private virtual CStringGuiValue mDrawoffLiquidTypeGui
		{
			get
			{
				return _mDrawoffLiquidTypeGui;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CStringGuiValue.ClickEventHandler obj = mDrawoffLiquidTypeGui_Click;
				if (_mDrawoffLiquidTypeGui != null)
				{
					_mDrawoffLiquidTypeGui.Click -= obj;
				}
				_mDrawoffLiquidTypeGui = value;
				if (_mDrawoffLiquidTypeGui != null)
				{
					_mDrawoffLiquidTypeGui.Click += obj;
				}
			}
		}

		public CTraySpacing traySpacing => mCurrentTraySpacing;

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
			this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.cmdSetDefaultLiquidFeedType = new System.Windows.Forms.Button();
			this.cmdChangeToGasFeed = new System.Windows.Forms.Button();
			this.txtLiquidFeedRate = new System.Windows.Forms.TextBox();
			this.fraCommon = new System.Windows.Forms.GroupBox();
			this.txtElevation = new System.Windows.Forms.Label();
			this.txtTraySpacing = new System.Windows.Forms.Label();
			this.txtDiameter = new System.Windows.Forms.Label();
			this.lblDiameter = new System.Windows.Forms.Label();
			this.lblTraySpacing = new System.Windows.Forms.Label();
			this.lblElevation = new System.Windows.Forms.Label();
			this.fraGasDrawoff = new System.Windows.Forms.GroupBox();
			this.cboDrawOffGasType = new System.Windows.Forms.ComboBox();
			this.txtGasDrawOffRate = new System.Windows.Forms.TextBox();
			this.txtGasDrawOffDensity = new System.Windows.Forms.TextBox();
			this.lblDrawOffGasType = new System.Windows.Forms.Label();
			this.lblGasDrawOffDensity = new System.Windows.Forms.Label();
			this.lblGasDrawOffRate = new System.Windows.Forms.Label();
			this.fraLiquidDrawoff = new System.Windows.Forms.GroupBox();
			this.cboDrawOffLiquidType = new System.Windows.Forms.ComboBox();
			this.txtLiquidDrawOffRate = new System.Windows.Forms.TextBox();
			this.txtLiquidDrawOffDensity = new System.Windows.Forms.TextBox();
			this.lblDrawOffLiquidType = new System.Windows.Forms.Label();
			this.lblLiquidDrawOffRate = new System.Windows.Forms.Label();
			this.lblLiquidDrawOffDensity = new System.Windows.Forms.Label();
			this.fraFeedGas = new System.Windows.Forms.GroupBox();
			this.chkMixedFeed = new System.Windows.Forms.CheckBox();
			this.cboFeedGasType = new System.Windows.Forms.ComboBox();
			this.txtGasFeedDensity = new System.Windows.Forms.TextBox();
			this.txtGasFeedRate = new System.Windows.Forms.TextBox();
			this.lblFeedGasType = new System.Windows.Forms.Label();
			this.lblGasFeedRate = new System.Windows.Forms.Label();
			this.lblGasFeedDensity = new System.Windows.Forms.Label();
			this.txtExistingNozzlePosition = new System.Windows.Forms.TextBox();
			this.fraFeedLiquid = new System.Windows.Forms.GroupBox();
			this.fraFlash = new System.Windows.Forms.GroupBox();
			this.cmdCalculateGasFraction = new System.Windows.Forms.Button();
			this.txtMassFractionOfFlashToTotalVapour = new System.Windows.Forms.TextBox();
			this.cboFlashSystem = new System.Windows.Forms.ComboBox();
			this.lblLiquidFeedFlash = new System.Windows.Forms.Label();
			this.lblFeedLiquidFlashSystem = new System.Windows.Forms.Label();
			this.chkSuperheatedLiquidFeed = new System.Windows.Forms.CheckBox();
			this.cboFeedLiquidType = new System.Windows.Forms.ComboBox();
			this.txtLiquidFeedDensity = new System.Windows.Forms.TextBox();
			this.lblFeedLiquidType = new System.Windows.Forms.Label();
			this.lblLiquidFeedDensity = new System.Windows.Forms.Label();
			this.lblLiquidFeedRate = new System.Windows.Forms.Label();
			this.cmdCancel = new System.Windows.Forms.Button();
			this.cmdOk = new System.Windows.Forms.Button();
			this.cboStreamType = new System.Windows.Forms.ComboBox();
			this.cboPosition = new System.Windows.Forms.ComboBox();
			this.chkExistingNozzle = new System.Windows.Forms.CheckBox();
			this.lblStreamType = new System.Windows.Forms.Label();
			this.lblPosition = new System.Windows.Forms.Label();
			this.lblExistingNozzlePosition = new System.Windows.Forms.Label();
			this.epError = new System.Windows.Forms.ErrorProvider(this.components);
			this.epWarning = new System.Windows.Forms.ErrorProvider(this.components);
			this.HelpProvider = new System.Windows.Forms.HelpProvider();
			this.fraCommon.SuspendLayout();
			this.fraGasDrawoff.SuspendLayout();
			this.fraLiquidDrawoff.SuspendLayout();
			this.fraFeedGas.SuspendLayout();
			this.fraFeedLiquid.SuspendLayout();
			this.fraFlash.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.epError).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).BeginInit();
			this.SuspendLayout();
			this.cmdSetDefaultLiquidFeedType.BackColor = System.Drawing.SystemColors.Control;
			this.cmdSetDefaultLiquidFeedType.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdSetDefaultLiquidFeedType.ForeColor = System.Drawing.SystemColors.ControlText;
			System.Drawing.Point point2 = (this.cmdSetDefaultLiquidFeedType.Location = new System.Drawing.Point(200, 16));
			this.cmdSetDefaultLiquidFeedType.Name = "cmdSetDefaultLiquidFeedType";
			this.cmdSetDefaultLiquidFeedType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			System.Drawing.Size size2 = (this.cmdSetDefaultLiquidFeedType.Size = new System.Drawing.Size(25, 21));
			this.cmdSetDefaultLiquidFeedType.TabIndex = 5;
			this.cmdSetDefaultLiquidFeedType.Text = "<=";
			this.ToolTip1.SetToolTip(this.cmdSetDefaultLiquidFeedType, "Set default feed type");
			this.cmdSetDefaultLiquidFeedType.UseVisualStyleBackColor = false;
			this.cmdChangeToGasFeed.BackColor = System.Drawing.SystemColors.Control;
			this.cmdChangeToGasFeed.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdChangeToGasFeed.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdChangeToGasFeed.Location = new System.Drawing.Point(152, 32));
			this.cmdChangeToGasFeed.Name = "cmdChangeToGasFeed";
			this.cmdChangeToGasFeed.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdChangeToGasFeed.Size = new System.Drawing.Size(33, 17));
			this.cmdChangeToGasFeed.TabIndex = 51;
			this.cmdChangeToGasFeed.Text = ">>>";
			this.ToolTip1.SetToolTip(this.cmdChangeToGasFeed, "Change to gas feed...");
			this.cmdChangeToGasFeed.UseVisualStyleBackColor = false;
			this.cmdChangeToGasFeed.Visible = false;
			this.txtLiquidFeedRate.AcceptsReturn = true;
			this.txtLiquidFeedRate.BackColor = System.Drawing.SystemColors.Window;
			this.txtLiquidFeedRate.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtLiquidFeedRate.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtLiquidFeedRate.Location = new System.Drawing.Point(108, 40));
			this.txtLiquidFeedRate.MaxLength = 0;
			this.txtLiquidFeedRate.Multiline = true;
			this.txtLiquidFeedRate.Name = "txtLiquidFeedRate";
			this.txtLiquidFeedRate.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtLiquidFeedRate.Size = new System.Drawing.Size(73, 21));
			this.txtLiquidFeedRate.TabIndex = 6;
			this.txtLiquidFeedRate.Text = "0";
			this.ToolTip1.SetToolTip(this.txtLiquidFeedRate, "Doubleklick for default value.");
			this.fraCommon.BackColor = System.Drawing.SystemColors.Control;
			this.fraCommon.Controls.Add(this.txtElevation);
			this.fraCommon.Controls.Add(this.txtTraySpacing);
			this.fraCommon.Controls.Add(this.txtDiameter);
			this.fraCommon.Controls.Add(this.lblDiameter);
			this.fraCommon.Controls.Add(this.lblTraySpacing);
			this.fraCommon.Controls.Add(this.lblElevation);
			this.fraCommon.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraCommon.Location = new System.Drawing.Point(8, 288));
			this.fraCommon.Name = "fraCommon";
			System.Windows.Forms.Padding padding2 = (this.fraCommon.Padding = new System.Windows.Forms.Padding(0));
			this.fraCommon.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraCommon.Size = new System.Drawing.Size(249, 97));
			this.fraCommon.TabIndex = 41;
			this.fraCommon.TabStop = false;
			this.fraCommon.Text = "Common";
			this.txtElevation.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtElevation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtElevation.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtElevation.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtElevation.Location = new System.Drawing.Point(112, 64));
			this.txtElevation.Name = "txtElevation";
			this.txtElevation.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtElevation.Size = new System.Drawing.Size(73, 21));
			this.txtElevation.TabIndex = 54;
			this.txtTraySpacing.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtTraySpacing.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTraySpacing.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtTraySpacing.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtTraySpacing.Location = new System.Drawing.Point(112, 40));
			this.txtTraySpacing.Name = "txtTraySpacing";
			this.txtTraySpacing.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtTraySpacing.Size = new System.Drawing.Size(73, 21));
			this.txtTraySpacing.TabIndex = 53;
			this.txtDiameter.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtDiameter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDiameter.Cursor = System.Windows.Forms.Cursors.Default;
			this.txtDiameter.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtDiameter.Location = new System.Drawing.Point(112, 16));
			this.txtDiameter.Name = "txtDiameter";
			this.txtDiameter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtDiameter.Size = new System.Drawing.Size(73, 21));
			this.txtDiameter.TabIndex = 52;
			this.lblDiameter.AutoSize = true;
			this.lblDiameter.BackColor = System.Drawing.SystemColors.Control;
			this.lblDiameter.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDiameter.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDiameter.Location = new System.Drawing.Point(8, 20));
			this.lblDiameter.Name = "lblDiameter";
			this.lblDiameter.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDiameter.Size = new System.Drawing.Size(74, 13));
			this.lblDiameter.TabIndex = 44;
			this.lblDiameter.Text = "Diameter [mm]";
			this.lblDiameter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblTraySpacing.AutoSize = true;
			this.lblTraySpacing.BackColor = System.Drawing.SystemColors.Control;
			this.lblTraySpacing.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblTraySpacing.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblTraySpacing.Location = new System.Drawing.Point(8, 44));
			this.lblTraySpacing.Name = "lblTraySpacing";
			this.lblTraySpacing.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblTraySpacing.Size = new System.Drawing.Size(92, 13));
			this.lblTraySpacing.TabIndex = 43;
			this.lblTraySpacing.Text = "TraySpacing [mm]";
			this.lblTraySpacing.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblElevation.AutoSize = true;
			this.lblElevation.BackColor = System.Drawing.SystemColors.Control;
			this.lblElevation.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblElevation.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblElevation.Location = new System.Drawing.Point(8, 68));
			this.lblElevation.Name = "lblElevation";
			this.lblElevation.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblElevation.Size = new System.Drawing.Size(76, 13));
			this.lblElevation.TabIndex = 42;
			this.lblElevation.Text = "Elevation [mm]";
			this.lblElevation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.fraGasDrawoff.BackColor = System.Drawing.SystemColors.Control;
			this.fraGasDrawoff.Controls.Add(this.cboDrawOffGasType);
			this.fraGasDrawoff.Controls.Add(this.txtGasDrawOffRate);
			this.fraGasDrawoff.Controls.Add(this.txtGasDrawOffDensity);
			this.fraGasDrawoff.Controls.Add(this.lblDrawOffGasType);
			this.fraGasDrawoff.Controls.Add(this.lblGasDrawOffDensity);
			this.fraGasDrawoff.Controls.Add(this.lblGasDrawOffRate);
			this.fraGasDrawoff.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraGasDrawoff.Location = new System.Drawing.Point(304, 240));
			this.fraGasDrawoff.Name = "fraGasDrawoff";
			padding2 = (this.fraGasDrawoff.Padding = new System.Windows.Forms.Padding(0));
			this.fraGasDrawoff.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraGasDrawoff.Size = new System.Drawing.Size(249, 97));
			this.fraGasDrawoff.TabIndex = 34;
			this.fraGasDrawoff.TabStop = false;
			this.fraGasDrawoff.Text = "Gas DrawOff";
			this.cboDrawOffGasType.BackColor = System.Drawing.SystemColors.Window;
			this.cboDrawOffGasType.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboDrawOffGasType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDrawOffGasType.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboDrawOffGasType.Location = new System.Drawing.Point(108, 16));
			this.cboDrawOffGasType.Name = "cboDrawOffGasType";
			this.cboDrawOffGasType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboDrawOffGasType.Size = new System.Drawing.Size(73, 21));
			this.cboDrawOffGasType.TabIndex = 19;
			this.txtGasDrawOffRate.AcceptsReturn = true;
			this.txtGasDrawOffRate.BackColor = System.Drawing.SystemColors.Window;
			this.txtGasDrawOffRate.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtGasDrawOffRate.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtGasDrawOffRate.Location = new System.Drawing.Point(108, 40));
			this.txtGasDrawOffRate.MaxLength = 0;
			this.txtGasDrawOffRate.Multiline = true;
			this.txtGasDrawOffRate.Name = "txtGasDrawOffRate";
			this.txtGasDrawOffRate.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtGasDrawOffRate.Size = new System.Drawing.Size(73, 21));
			this.txtGasDrawOffRate.TabIndex = 20;
			this.txtGasDrawOffDensity.AcceptsReturn = true;
			this.txtGasDrawOffDensity.BackColor = System.Drawing.SystemColors.Window;
			this.txtGasDrawOffDensity.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtGasDrawOffDensity.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtGasDrawOffDensity.Location = new System.Drawing.Point(108, 64));
			this.txtGasDrawOffDensity.MaxLength = 0;
			this.txtGasDrawOffDensity.Multiline = true;
			this.txtGasDrawOffDensity.Name = "txtGasDrawOffDensity";
			this.txtGasDrawOffDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtGasDrawOffDensity.Size = new System.Drawing.Size(73, 21));
			this.txtGasDrawOffDensity.TabIndex = 21;
			this.lblDrawOffGasType.AutoSize = true;
			this.lblDrawOffGasType.BackColor = System.Drawing.SystemColors.Control;
			this.lblDrawOffGasType.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDrawOffGasType.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDrawOffGasType.Location = new System.Drawing.Point(8, 20));
			this.lblDrawOffGasType.Name = "lblDrawOffGasType";
			this.lblDrawOffGasType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDrawOffGasType.Size = new System.Drawing.Size(34, 13));
			this.lblDrawOffGasType.TabIndex = 40;
			this.lblDrawOffGasType.Text = "Type:";
			this.lblDrawOffGasType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblGasDrawOffDensity.AutoSize = true;
			this.lblGasDrawOffDensity.BackColor = System.Drawing.SystemColors.Control;
			this.lblGasDrawOffDensity.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblGasDrawOffDensity.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblGasDrawOffDensity.Location = new System.Drawing.Point(10, 67));
			this.lblGasDrawOffDensity.Name = "lblGasDrawOffDensity";
			this.lblGasDrawOffDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblGasDrawOffDensity.Size = new System.Drawing.Size(82, 13));
			this.lblGasDrawOffDensity.TabIndex = 36;
			this.lblGasDrawOffDensity.Text = "RhoSG [kg/m3]";
			this.lblGasDrawOffDensity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblGasDrawOffRate.AutoSize = true;
			this.lblGasDrawOffRate.BackColor = System.Drawing.Color.Transparent;
			this.lblGasDrawOffRate.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblGasDrawOffRate.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblGasDrawOffRate.Location = new System.Drawing.Point(10, 43));
			this.lblGasDrawOffRate.Name = "lblGasDrawOffRate";
			this.lblGasDrawOffRate.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblGasDrawOffRate.Size = new System.Drawing.Size(73, 13));
			this.lblGasDrawOffRate.TabIndex = 35;
			this.lblGasDrawOffRate.Text = "SGmax [kg/h]";
			this.lblGasDrawOffRate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.fraLiquidDrawoff.BackColor = System.Drawing.SystemColors.Control;
			this.fraLiquidDrawoff.Controls.Add(this.cboDrawOffLiquidType);
			this.fraLiquidDrawoff.Controls.Add(this.txtLiquidDrawOffRate);
			this.fraLiquidDrawoff.Controls.Add(this.txtLiquidDrawOffDensity);
			this.fraLiquidDrawoff.Controls.Add(this.lblDrawOffLiquidType);
			this.fraLiquidDrawoff.Controls.Add(this.lblLiquidDrawOffRate);
			this.fraLiquidDrawoff.Controls.Add(this.lblLiquidDrawOffDensity);
			this.fraLiquidDrawoff.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraLiquidDrawoff.Location = new System.Drawing.Point(304, 16));
			this.fraLiquidDrawoff.Name = "fraLiquidDrawoff";
			padding2 = (this.fraLiquidDrawoff.Padding = new System.Windows.Forms.Padding(0));
			this.fraLiquidDrawoff.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraLiquidDrawoff.Size = new System.Drawing.Size(249, 97));
			this.fraLiquidDrawoff.TabIndex = 31;
			this.fraLiquidDrawoff.TabStop = false;
			this.fraLiquidDrawoff.Text = "Liquid DrawOff";
			this.cboDrawOffLiquidType.BackColor = System.Drawing.SystemColors.Window;
			this.cboDrawOffLiquidType.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboDrawOffLiquidType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDrawOffLiquidType.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboDrawOffLiquidType.Location = new System.Drawing.Point(108, 16));
			this.cboDrawOffLiquidType.Name = "cboDrawOffLiquidType";
			this.cboDrawOffLiquidType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboDrawOffLiquidType.Size = new System.Drawing.Size(73, 21));
			this.cboDrawOffLiquidType.TabIndex = 12;
			this.txtLiquidDrawOffRate.AcceptsReturn = true;
			this.txtLiquidDrawOffRate.BackColor = System.Drawing.SystemColors.Window;
			this.txtLiquidDrawOffRate.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtLiquidDrawOffRate.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtLiquidDrawOffRate.Location = new System.Drawing.Point(108, 40));
			this.txtLiquidDrawOffRate.MaxLength = 0;
			this.txtLiquidDrawOffRate.Name = "txtLiquidDrawOffRate";
			this.txtLiquidDrawOffRate.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtLiquidDrawOffRate.Size = new System.Drawing.Size(73, 20));
			this.txtLiquidDrawOffRate.TabIndex = 13;
			this.txtLiquidDrawOffRate.Text = "0";
			this.txtLiquidDrawOffDensity.AcceptsReturn = true;
			this.txtLiquidDrawOffDensity.BackColor = System.Drawing.SystemColors.Window;
			this.txtLiquidDrawOffDensity.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtLiquidDrawOffDensity.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtLiquidDrawOffDensity.Location = new System.Drawing.Point(108, 64));
			this.txtLiquidDrawOffDensity.MaxLength = 0;
			this.txtLiquidDrawOffDensity.Name = "txtLiquidDrawOffDensity";
			this.txtLiquidDrawOffDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtLiquidDrawOffDensity.Size = new System.Drawing.Size(73, 20));
			this.txtLiquidDrawOffDensity.TabIndex = 14;
			this.txtLiquidDrawOffDensity.Text = "0";
			this.lblDrawOffLiquidType.AutoSize = true;
			this.lblDrawOffLiquidType.BackColor = System.Drawing.SystemColors.Control;
			this.lblDrawOffLiquidType.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblDrawOffLiquidType.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblDrawOffLiquidType.Location = new System.Drawing.Point(8, 20));
			this.lblDrawOffLiquidType.Name = "lblDrawOffLiquidType";
			this.lblDrawOffLiquidType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblDrawOffLiquidType.Size = new System.Drawing.Size(31, 13));
			this.lblDrawOffLiquidType.TabIndex = 38;
			this.lblDrawOffLiquidType.Text = "Type";
			this.lblDrawOffLiquidType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblLiquidDrawOffRate.AutoSize = true;
			this.lblLiquidDrawOffRate.BackColor = System.Drawing.SystemColors.Control;
			this.lblLiquidDrawOffRate.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblLiquidDrawOffRate.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblLiquidDrawOffRate.Location = new System.Drawing.Point(10, 43));
			this.lblLiquidDrawOffRate.Name = "lblLiquidDrawOffRate";
			this.lblLiquidDrawOffRate.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblLiquidDrawOffRate.Size = new System.Drawing.Size(71, 13));
			this.lblLiquidDrawOffRate.TabIndex = 33;
			this.lblLiquidDrawOffRate.Text = "SLmax [kg/h]";
			this.lblLiquidDrawOffRate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblLiquidDrawOffDensity.AutoSize = true;
			this.lblLiquidDrawOffDensity.BackColor = System.Drawing.SystemColors.Control;
			this.lblLiquidDrawOffDensity.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblLiquidDrawOffDensity.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblLiquidDrawOffDensity.Location = new System.Drawing.Point(10, 67));
			this.lblLiquidDrawOffDensity.Name = "lblLiquidDrawOffDensity";
			this.lblLiquidDrawOffDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblLiquidDrawOffDensity.Size = new System.Drawing.Size(80, 13));
			this.lblLiquidDrawOffDensity.TabIndex = 32;
			this.lblLiquidDrawOffDensity.Text = "RhoSL [kg/m3]";
			this.lblLiquidDrawOffDensity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.fraFeedGas.BackColor = System.Drawing.SystemColors.Control;
			this.fraFeedGas.Controls.Add(this.chkMixedFeed);
			this.fraFeedGas.Controls.Add(this.cboFeedGasType);
			this.fraFeedGas.Controls.Add(this.txtGasFeedDensity);
			this.fraFeedGas.Controls.Add(this.txtGasFeedRate);
			this.fraFeedGas.Controls.Add(this.lblFeedGasType);
			this.fraFeedGas.Controls.Add(this.lblGasFeedRate);
			this.fraFeedGas.Controls.Add(this.lblGasFeedDensity);
			this.fraFeedGas.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraFeedGas.Location = new System.Drawing.Point(304, 120));
			this.fraFeedGas.Name = "fraFeedGas";
			padding2 = (this.fraFeedGas.Padding = new System.Windows.Forms.Padding(0));
			this.fraFeedGas.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraFeedGas.Size = new System.Drawing.Size(249, 113));
			this.fraFeedGas.TabIndex = 28;
			this.fraFeedGas.TabStop = false;
			this.fraFeedGas.Text = "Gas Feed";
			this.chkMixedFeed.BackColor = System.Drawing.SystemColors.Control;
			this.chkMixedFeed.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.chkMixedFeed.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkMixedFeed.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkMixedFeed.Location = new System.Drawing.Point(13, 88));
			this.chkMixedFeed.Name = "chkMixedFeed";
			this.chkMixedFeed.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkMixedFeed.Size = new System.Drawing.Size(140, 17));
			this.chkMixedFeed.TabIndex = 18;
			this.chkMixedFeed.Text = "Mixed Feed";
			this.chkMixedFeed.UseVisualStyleBackColor = false;
			this.cboFeedGasType.BackColor = System.Drawing.SystemColors.Window;
			this.cboFeedGasType.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboFeedGasType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboFeedGasType.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboFeedGasType.Location = new System.Drawing.Point(108, 16));
			this.cboFeedGasType.Name = "cboFeedGasType";
			this.cboFeedGasType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboFeedGasType.Size = new System.Drawing.Size(73, 21));
			this.cboFeedGasType.TabIndex = 15;
			this.txtGasFeedDensity.AcceptsReturn = true;
			this.txtGasFeedDensity.BackColor = System.Drawing.SystemColors.Window;
			this.txtGasFeedDensity.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtGasFeedDensity.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtGasFeedDensity.Location = new System.Drawing.Point(108, 64));
			this.txtGasFeedDensity.MaxLength = 0;
			this.txtGasFeedDensity.Multiline = true;
			this.txtGasFeedDensity.Name = "txtGasFeedDensity";
			this.txtGasFeedDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtGasFeedDensity.Size = new System.Drawing.Size(73, 21));
			this.txtGasFeedDensity.TabIndex = 17;
			this.txtGasFeedDensity.Text = "0";
			this.txtGasFeedRate.AcceptsReturn = true;
			this.txtGasFeedRate.BackColor = System.Drawing.SystemColors.Window;
			this.txtGasFeedRate.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtGasFeedRate.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtGasFeedRate.Location = new System.Drawing.Point(108, 40));
			this.txtGasFeedRate.MaxLength = 0;
			this.txtGasFeedRate.Multiline = true;
			this.txtGasFeedRate.Name = "txtGasFeedRate";
			this.txtGasFeedRate.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtGasFeedRate.Size = new System.Drawing.Size(73, 21));
			this.txtGasFeedRate.TabIndex = 16;
			this.txtGasFeedRate.Text = "0";
			this.lblFeedGasType.AutoSize = true;
			this.lblFeedGasType.BackColor = System.Drawing.SystemColors.Control;
			this.lblFeedGasType.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFeedGasType.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblFeedGasType.Location = new System.Drawing.Point(8, 20));
			this.lblFeedGasType.Name = "lblFeedGasType";
			this.lblFeedGasType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFeedGasType.Size = new System.Drawing.Size(31, 13));
			this.lblFeedGasType.TabIndex = 39;
			this.lblFeedGasType.Text = "Type";
			this.lblFeedGasType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblGasFeedRate.AutoSize = true;
			this.lblGasFeedRate.BackColor = System.Drawing.Color.Transparent;
			this.lblGasFeedRate.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblGasFeedRate.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblGasFeedRate.Location = new System.Drawing.Point(10, 43));
			this.lblGasFeedRate.Name = "lblGasFeedRate";
			this.lblGasFeedRate.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblGasFeedRate.Size = new System.Drawing.Size(72, 13));
			this.lblGasFeedRate.TabIndex = 30;
			this.lblGasFeedRate.Text = "FGmax [kg/h]";
			this.lblGasFeedRate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblGasFeedDensity.AutoSize = true;
			this.lblGasFeedDensity.BackColor = System.Drawing.SystemColors.Control;
			this.lblGasFeedDensity.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblGasFeedDensity.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblGasFeedDensity.Location = new System.Drawing.Point(10, 67));
			this.lblGasFeedDensity.Name = "lblGasFeedDensity";
			this.lblGasFeedDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblGasFeedDensity.Size = new System.Drawing.Size(81, 13));
			this.lblGasFeedDensity.TabIndex = 29;
			this.lblGasFeedDensity.Text = "RhoFG [kg/m3]";
			this.lblGasFeedDensity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.txtExistingNozzlePosition.AcceptsReturn = true;
			this.txtExistingNozzlePosition.BackColor = System.Drawing.SystemColors.Window;
			this.txtExistingNozzlePosition.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtExistingNozzlePosition.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtExistingNozzlePosition.Location = new System.Drawing.Point(192, 16));
			this.txtExistingNozzlePosition.MaxLength = 6;
			this.txtExistingNozzlePosition.Name = "txtExistingNozzlePosition";
			this.txtExistingNozzlePosition.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtExistingNozzlePosition.Size = new System.Drawing.Size(65, 20));
			this.txtExistingNozzlePosition.TabIndex = 1;
			this.fraFeedLiquid.BackColor = System.Drawing.SystemColors.Control;
			this.fraFeedLiquid.Controls.Add(this.cmdSetDefaultLiquidFeedType);
			this.fraFeedLiquid.Controls.Add(this.fraFlash);
			this.fraFeedLiquid.Controls.Add(this.chkSuperheatedLiquidFeed);
			this.fraFeedLiquid.Controls.Add(this.cboFeedLiquidType);
			this.fraFeedLiquid.Controls.Add(this.txtLiquidFeedDensity);
			this.fraFeedLiquid.Controls.Add(this.txtLiquidFeedRate);
			this.fraFeedLiquid.Controls.Add(this.lblFeedLiquidType);
			this.fraFeedLiquid.Controls.Add(this.lblLiquidFeedDensity);
			this.fraFeedLiquid.Controls.Add(this.lblLiquidFeedRate);
			this.fraFeedLiquid.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraFeedLiquid.Location = new System.Drawing.Point(8, 112));
			this.fraFeedLiquid.Name = "fraFeedLiquid";
			padding2 = (this.fraFeedLiquid.Padding = new System.Windows.Forms.Padding(0));
			this.fraFeedLiquid.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraFeedLiquid.Size = new System.Drawing.Size(249, 169));
			this.fraFeedLiquid.TabIndex = 24;
			this.fraFeedLiquid.TabStop = false;
			this.fraFeedLiquid.Text = "Liquid Feed";
			this.fraFlash.BackColor = System.Drawing.SystemColors.Control;
			this.fraFlash.Controls.Add(this.cmdChangeToGasFeed);
			this.fraFlash.Controls.Add(this.cmdCalculateGasFraction);
			this.fraFlash.Controls.Add(this.txtMassFractionOfFlashToTotalVapour);
			this.fraFlash.Controls.Add(this.cboFlashSystem);
			this.fraFlash.Controls.Add(this.lblLiquidFeedFlash);
			this.fraFlash.Controls.Add(this.lblFeedLiquidFlashSystem);
			this.fraFlash.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.fraFlash.Location = new System.Drawing.Point(10, 112));
			this.fraFlash.Name = "fraFlash";
			padding2 = (this.fraFlash.Padding = new System.Windows.Forms.Padding(0));
			this.fraFlash.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.fraFlash.Size = new System.Drawing.Size(229, 49));
			this.fraFlash.TabIndex = 46;
			this.fraFlash.TabStop = false;
			this.fraFlash.Text = "Flash";
			this.fraFlash.Visible = false;
			this.cmdCalculateGasFraction.BackColor = System.Drawing.SystemColors.Control;
			this.cmdCalculateGasFraction.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdCalculateGasFraction.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdCalculateGasFraction.Location = new System.Drawing.Point(190, 16));
			this.cmdCalculateGasFraction.Name = "cmdCalculateGasFraction";
			this.cmdCalculateGasFraction.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdCalculateGasFraction.Size = new System.Drawing.Size(25, 21));
			this.cmdCalculateGasFraction.TabIndex = 10;
			this.cmdCalculateGasFraction.Text = "<=";
			this.cmdCalculateGasFraction.UseVisualStyleBackColor = false;
			this.txtMassFractionOfFlashToTotalVapour.AcceptsReturn = true;
			this.txtMassFractionOfFlashToTotalVapour.BackColor = System.Drawing.SystemColors.Window;
			this.txtMassFractionOfFlashToTotalVapour.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtMassFractionOfFlashToTotalVapour.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtMassFractionOfFlashToTotalVapour.Location = new System.Drawing.Point(100, 16));
			this.txtMassFractionOfFlashToTotalVapour.MaxLength = 0;
			this.txtMassFractionOfFlashToTotalVapour.Multiline = true;
			this.txtMassFractionOfFlashToTotalVapour.Name = "txtMassFractionOfFlashToTotalVapour";
			this.txtMassFractionOfFlashToTotalVapour.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtMassFractionOfFlashToTotalVapour.Size = new System.Drawing.Size(73, 21));
			this.txtMassFractionOfFlashToTotalVapour.TabIndex = 9;
			this.txtMassFractionOfFlashToTotalVapour.Text = "0";
			this.cboFlashSystem.BackColor = System.Drawing.SystemColors.Window;
			this.cboFlashSystem.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboFlashSystem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboFlashSystem.ForeColor = System.Drawing.SystemColors.WindowText;
			this.cboFlashSystem.Items.AddRange(new object[1] { "NONE" });
			point2 = (this.cboFlashSystem.Location = new System.Drawing.Point(100, 40));
			this.cboFlashSystem.Name = "cboFlashSystem";
			this.cboFlashSystem.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboFlashSystem.Size = new System.Drawing.Size(73, 21));
			this.cboFlashSystem.TabIndex = 11;
			this.cboFlashSystem.Visible = false;
			this.lblLiquidFeedFlash.AutoSize = true;
			this.lblLiquidFeedFlash.BackColor = System.Drawing.SystemColors.Control;
			this.lblLiquidFeedFlash.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblLiquidFeedFlash.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblLiquidFeedFlash.Location = new System.Drawing.Point(2, 20));
			this.lblLiquidFeedFlash.Name = "lblLiquidFeedFlash";
			this.lblLiquidFeedFlash.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblLiquidFeedFlash.Size = new System.Drawing.Size(83, 13));
			this.lblLiquidFeedFlash.TabIndex = 48;
			this.lblLiquidFeedFlash.Text = "Flash mFoG [%] ";
			this.lblLiquidFeedFlash.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblFeedLiquidFlashSystem.BackColor = System.Drawing.SystemColors.Control;
			this.lblFeedLiquidFlashSystem.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFeedLiquidFlashSystem.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblFeedLiquidFlashSystem.Location = new System.Drawing.Point(2, 43));
			this.lblFeedLiquidFlashSystem.Name = "lblFeedLiquidFlashSystem";
			this.lblFeedLiquidFlashSystem.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFeedLiquidFlashSystem.Size = new System.Drawing.Size(93, 15));
			this.lblFeedLiquidFlashSystem.TabIndex = 47;
			this.lblFeedLiquidFlashSystem.Text = "Feed flash system";
			this.lblFeedLiquidFlashSystem.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.lblFeedLiquidFlashSystem.Visible = false;
			this.chkSuperheatedLiquidFeed.BackColor = System.Drawing.SystemColors.Control;
			this.chkSuperheatedLiquidFeed.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.chkSuperheatedLiquidFeed.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkSuperheatedLiquidFeed.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkSuperheatedLiquidFeed.Location = new System.Drawing.Point(8, 88));
			this.chkSuperheatedLiquidFeed.Name = "chkSuperheatedLiquidFeed";
			this.chkSuperheatedLiquidFeed.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkSuperheatedLiquidFeed.Size = new System.Drawing.Size(139, 19));
			this.chkSuperheatedLiquidFeed.TabIndex = 8;
			this.chkSuperheatedLiquidFeed.Text = "superheated liq. feed";
			this.chkSuperheatedLiquidFeed.UseVisualStyleBackColor = false;
			this.cboFeedLiquidType.BackColor = System.Drawing.SystemColors.Window;
			this.cboFeedLiquidType.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboFeedLiquidType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboFeedLiquidType.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboFeedLiquidType.Location = new System.Drawing.Point(108, 16));
			this.cboFeedLiquidType.Name = "cboFeedLiquidType";
			this.cboFeedLiquidType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboFeedLiquidType.Size = new System.Drawing.Size(73, 21));
			this.cboFeedLiquidType.TabIndex = 4;
			this.txtLiquidFeedDensity.AcceptsReturn = true;
			this.txtLiquidFeedDensity.BackColor = System.Drawing.SystemColors.Window;
			this.txtLiquidFeedDensity.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtLiquidFeedDensity.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.txtLiquidFeedDensity.Location = new System.Drawing.Point(108, 64));
			this.txtLiquidFeedDensity.MaxLength = 0;
			this.txtLiquidFeedDensity.Multiline = true;
			this.txtLiquidFeedDensity.Name = "txtLiquidFeedDensity";
			this.txtLiquidFeedDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.txtLiquidFeedDensity.Size = new System.Drawing.Size(73, 21));
			this.txtLiquidFeedDensity.TabIndex = 7;
			this.txtLiquidFeedDensity.Text = "0";
			this.lblFeedLiquidType.AutoSize = true;
			this.lblFeedLiquidType.BackColor = System.Drawing.SystemColors.Control;
			this.lblFeedLiquidType.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblFeedLiquidType.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblFeedLiquidType.Location = new System.Drawing.Point(10, 20));
			this.lblFeedLiquidType.Name = "lblFeedLiquidType";
			this.lblFeedLiquidType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblFeedLiquidType.Size = new System.Drawing.Size(31, 13));
			this.lblFeedLiquidType.TabIndex = 37;
			this.lblFeedLiquidType.Text = "Type";
			this.lblFeedLiquidType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblLiquidFeedDensity.AutoSize = true;
			this.lblLiquidFeedDensity.BackColor = System.Drawing.SystemColors.Control;
			this.lblLiquidFeedDensity.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblLiquidFeedDensity.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblLiquidFeedDensity.Location = new System.Drawing.Point(10, 67));
			this.lblLiquidFeedDensity.Name = "lblLiquidFeedDensity";
			this.lblLiquidFeedDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblLiquidFeedDensity.Size = new System.Drawing.Size(79, 13));
			this.lblLiquidFeedDensity.TabIndex = 26;
			this.lblLiquidFeedDensity.Text = "RhoFL [kg/m3]";
			this.lblLiquidFeedDensity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblLiquidFeedRate.AutoSize = true;
			this.lblLiquidFeedRate.BackColor = System.Drawing.SystemColors.Control;
			this.lblLiquidFeedRate.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblLiquidFeedRate.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.lblLiquidFeedRate.Location = new System.Drawing.Point(10, 43));
			this.lblLiquidFeedRate.Name = "lblLiquidFeedRate";
			this.lblLiquidFeedRate.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblLiquidFeedRate.Size = new System.Drawing.Size(70, 13));
			this.lblLiquidFeedRate.TabIndex = 25;
			this.lblLiquidFeedRate.Text = "FLmax [kg/h]";
			this.lblLiquidFeedRate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdCancel.BackColor = System.Drawing.SystemColors.Control;
			this.cmdCancel.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdCancel.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdCancel.Location = new System.Drawing.Point(56, 392));
			this.cmdCancel.Name = "cmdCancel";
			this.cmdCancel.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdCancel.Size = new System.Drawing.Size(97, 25));
			this.cmdCancel.TabIndex = 23;
			this.cmdCancel.Text = "&Cancel";
			this.cmdCancel.UseVisualStyleBackColor = false;
			this.cmdOk.BackColor = System.Drawing.SystemColors.Control;
			this.cmdOk.Cursor = System.Windows.Forms.Cursors.Default;
			this.cmdOk.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.cmdOk.Location = new System.Drawing.Point(160, 392));
			this.cmdOk.Name = "cmdOk";
			this.cmdOk.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cmdOk.Size = new System.Drawing.Size(97, 25));
			this.cmdOk.TabIndex = 22;
			this.cmdOk.Text = "&Ok";
			this.cmdOk.UseVisualStyleBackColor = false;
			this.cboStreamType.BackColor = System.Drawing.SystemColors.Window;
			this.cboStreamType.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboStreamType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboStreamType.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboStreamType.Location = new System.Drawing.Point(92, 80));
			this.cboStreamType.Name = "cboStreamType";
			this.cboStreamType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboStreamType.Size = new System.Drawing.Size(100, 21));
			this.cboStreamType.TabIndex = 3;
			this.cboPosition.BackColor = System.Drawing.SystemColors.Window;
			this.cboPosition.Cursor = System.Windows.Forms.Cursors.Default;
			this.cboPosition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboPosition.ForeColor = System.Drawing.SystemColors.WindowText;
			point2 = (this.cboPosition.Location = new System.Drawing.Point(92, 48));
			this.cboPosition.Name = "cboPosition";
			this.cboPosition.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.cboPosition.Size = new System.Drawing.Size(100, 21));
			this.cboPosition.TabIndex = 2;
			this.chkExistingNozzle.AutoSize = true;
			this.chkExistingNozzle.BackColor = System.Drawing.SystemColors.Control;
			this.chkExistingNozzle.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.chkExistingNozzle.Cursor = System.Windows.Forms.Cursors.Default;
			this.chkExistingNozzle.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.chkExistingNozzle.Location = new System.Drawing.Point(16, 16));
			this.chkExistingNozzle.Name = "chkExistingNozzle";
			this.chkExistingNozzle.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.chkExistingNozzle.Size = new System.Drawing.Size(137, 17));
			this.chkExistingNozzle.TabIndex = 0;
			this.chkExistingNozzle.Text = "Existing Nozzle Position";
			this.chkExistingNozzle.UseVisualStyleBackColor = false;
			this.lblStreamType.AutoSize = true;
			this.lblStreamType.BackColor = System.Drawing.SystemColors.Control;
			this.lblStreamType.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblStreamType.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblStreamType.Location = new System.Drawing.Point(16, 84));
			this.lblStreamType.Name = "lblStreamType";
			this.lblStreamType.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblStreamType.Size = new System.Drawing.Size(67, 13));
			this.lblStreamType.TabIndex = 50;
			this.lblStreamType.Text = "Stream Type";
			this.lblStreamType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblPosition.AutoSize = true;
			this.lblPosition.BackColor = System.Drawing.SystemColors.Control;
			this.lblPosition.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblPosition.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblPosition.Location = new System.Drawing.Point(16, 52));
			this.lblPosition.Name = "lblPosition";
			this.lblPosition.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblPosition.Size = new System.Drawing.Size(44, 13));
			this.lblPosition.TabIndex = 49;
			this.lblPosition.Text = "Position";
			this.lblPosition.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblExistingNozzlePosition.BackColor = System.Drawing.SystemColors.Control;
			this.lblExistingNozzlePosition.Cursor = System.Windows.Forms.Cursors.Default;
			this.lblExistingNozzlePosition.ForeColor = System.Drawing.SystemColors.ControlText;
			point2 = (this.lblExistingNozzlePosition.Location = new System.Drawing.Point(160, 16));
			this.lblExistingNozzlePosition.Name = "lblExistingNozzlePosition";
			this.lblExistingNozzlePosition.RightToLeft = System.Windows.Forms.RightToLeft.No;
			size2 = (this.lblExistingNozzlePosition.Size = new System.Drawing.Size(33, 17));
			this.lblExistingNozzlePosition.TabIndex = 27;
			this.lblExistingNozzlePosition.Text = "[]:";
			this.epError.BlinkRate = 0;
			this.epError.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epError.ContainerControl = this;
			this.epWarning.BlinkRate = 0;
			this.epWarning.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
			this.epWarning.ContainerControl = this;
			System.Drawing.SizeF sizeF2 = (this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.BackColor = System.Drawing.SystemColors.Control;
			size2 = (this.ClientSize = new System.Drawing.Size(593, 425));
			this.ControlBox = false;
			this.Controls.Add(this.fraCommon);
			this.Controls.Add(this.fraGasDrawoff);
			this.Controls.Add(this.fraLiquidDrawoff);
			this.Controls.Add(this.fraFeedGas);
			this.Controls.Add(this.txtExistingNozzlePosition);
			this.Controls.Add(this.fraFeedLiquid);
			this.Controls.Add(this.cmdCancel);
			this.Controls.Add(this.cmdOk);
			this.Controls.Add(this.cboStreamType);
			this.Controls.Add(this.cboPosition);
			this.Controls.Add(this.chkExistingNozzle);
			this.Controls.Add(this.lblStreamType);
			this.Controls.Add(this.lblPosition);
			this.Controls.Add(this.lblExistingNozzlePosition);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.HelpProvider.SetHelpKeyword(this, "Overview");
			this.HelpProvider.SetHelpNavigator(this, System.Windows.Forms.HelpNavigator.KeywordIndex);
			point2 = (this.Location = new System.Drawing.Point(3, 29));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmTrayStreamDefinition";
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.HelpProvider.SetShowHelp(this, true);
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Stream Definition";
			this.fraCommon.ResumeLayout(false);
			this.fraCommon.PerformLayout();
			this.fraGasDrawoff.ResumeLayout(false);
			this.fraGasDrawoff.PerformLayout();
			this.fraLiquidDrawoff.ResumeLayout(false);
			this.fraLiquidDrawoff.PerformLayout();
			this.fraFeedGas.ResumeLayout(false);
			this.fraFeedGas.PerformLayout();
			this.fraFeedLiquid.ResumeLayout(false);
			this.fraFeedLiquid.PerformLayout();
			this.fraFlash.ResumeLayout(false);
			this.fraFlash.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.epError).EndInit();
			((System.ComponentModel.ISupportInitialize)this.epWarning).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		public frmTrayStreamDefinition(string aTSKey = "")
		{
			base.Disposed += frmTrayStreamDefinition_Disposed;
			base.FormClosing += frmTrayStreamDefinition_FormClosing;
			mInitializing = true;
			mInitializing = true;
			InitializeComponent();
			FormInit();
			mTraySpacingController = mdlSulcolGlobals.gProject.Column.TraySpacingController;
			if (Operators.CompareString(aTSKey, "", TextCompare: false) == 0)
			{
				mCurrentTraySpacing = new CTraySpacing();
				mMode = eEditMode.emAdd;
			}
			else
			{
				mCurrentTraySpacing = (CTraySpacing)mTraySpacingController.traySpacings[aTSKey];
				mMode = eEditMode.emEdit;
			}
			InitComponent();
			Width = 272;
			HelpProvider.HelpNamespace = FormAccess.FormMain().Helpfile;
			mInitializing = false;
		}

		internal new void Show()
		{
			mdlSulcolGlobals.Properties.ReadFormSizeAndPosition(this);
			base.Show();
		}

		private void InitComponent()
		{
			DisposeGuiValues();
			SetControlsEnabled();
			FillPositionCombo();
			FillStreamTypeCombo();
			FillFeedGasCombo();
			FillFeedLiquidCombo();
			FillDrawOffGasCombo();
			FillDrawOffLiquidCombo();
			mPositionGui = new CIntegerGuiValue();
			mPositionGui.Init(mCurrentTraySpacing.Position, mErrorHandler, aUseItemDataAsValue: true).ConnectComboBox(cboPosition, null, cboPosition_SelectedIndexChanged);
			mExistingNozzleGui = new CBoolGuiValue();
			mExistingNozzleGui.Init(mCurrentTraySpacing.ExistingNozzle).ConnectCheckBox(chkExistingNozzle, aInvertValue: false, chkExistingNozzle_CheckStateChanged);
			mExistingNozzleGuiPositionGui = new CGUIValue();
			mExistingNozzleGuiPositionGui.Init(mCurrentTraySpacing.ExistingNozzlePosition, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtExistingNozzlePosition, txtExistingNozzlePosition_Leave).ConnectUnitTypeLabel(lblExistingNozzlePosition);
			mElevationGui = new CGUIValue();
			mElevationGui.Init(mCurrentTraySpacing.Elevation, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtElevation, aUserCanChange: true).ConnectUnitTypeLabel(lblElevation);
			mTraySpacingGui = new CGUIValue();
			mTraySpacingGui.Init(mCurrentTraySpacing.traySpacing, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtTraySpacing, aUserCanChange: true).ConnectUnitTypeLabel(lblTraySpacing);
			mDiameterGui = new CGUIValue();
			mFeedLiquidTypeGui = new CStringGuiValue();
			mLiquidFeedRateGui = new CGUIValue();
			mLiquidFeedDensityGui = new CGUIValue();
			mSuperHeatedLiquidFeedGui = new CBoolGuiValue();
			mMassPercentOfFlashToTotalVapour = new CGUIValue();
			mFeedGasTypeGui = new CStringGuiValue();
			mGasFeedRateGui = new CGUIValue();
			mGasFeedDensityGui = new CGUIValue();
			mMixedGasFeedGui = new CBoolGuiValue();
			mDrawoffLiquidTypeGui = new CStringGuiValue();
			mLiquidDrawoffRateGui = new CGUIValue();
			mLiquidDrawOffDensityGui = new CGUIValue();
			mDrawoffGasTypeGui = new CStringGuiValue();
			mGasDrawOffRateGui = new CGUIValue();
			mGasDrawoffDensityGui = new CGUIValue();
			InitStreamGuiValue();
			if (mMode == eEditMode.emEdit)
			{
				cboStreamType.SelectedIndex = (int)mCurrentTraySpacing.StreamType;
				DoCalculation();
			}
		}

		private void DisposeGuiValues()
		{
			ClassExtensions.DisposeIfNotNothing(mPositionGui);
			mPositionGui = null;
			ClassExtensions.DisposeIfNotNothing(mExistingNozzleGuiPositionGui);
			mExistingNozzleGuiPositionGui = null;
			ClassExtensions.DisposeIfNotNothing(mExistingNozzleGui);
			mExistingNozzleGui = null;
			ClassExtensions.DisposeIfNotNothing(mElevationGui);
			mElevationGui = null;
			ClassExtensions.DisposeIfNotNothing(mDiameterGui);
			mDiameterGui = null;
			ClassExtensions.DisposeIfNotNothing(mTraySpacingGui);
			mTraySpacingGui = null;
			ClassExtensions.DisposeIfNotNothing(mFeedGasTypeGui);
			mFeedGasTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mFeedLiquidTypeGui);
			mFeedLiquidTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mDrawoffGasTypeGui);
			mDrawoffGasTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mDrawoffLiquidTypeGui);
			mDrawoffLiquidTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mLiquidFeedRateGui);
			mLiquidFeedRateGui = null;
			ClassExtensions.DisposeIfNotNothing(mGasFeedRateGui);
			mGasFeedRateGui = null;
			ClassExtensions.DisposeIfNotNothing(mLiquidDrawoffRateGui);
			mLiquidDrawoffRateGui = null;
			ClassExtensions.DisposeIfNotNothing(mGasDrawOffRateGui);
			mGasDrawOffRateGui = null;
			ClassExtensions.DisposeIfNotNothing(mLiquidFeedDensityGui);
			mLiquidFeedDensityGui = null;
			ClassExtensions.DisposeIfNotNothing(mGasFeedDensityGui);
			mGasFeedDensityGui = null;
			ClassExtensions.DisposeIfNotNothing(mLiquidDrawOffDensityGui);
			mLiquidDrawOffDensityGui = null;
			ClassExtensions.DisposeIfNotNothing(mGasDrawoffDensityGui);
			mGasDrawoffDensityGui = null;
			ClassExtensions.DisposeIfNotNothing(mSuperHeatedLiquidFeedGui);
			mSuperHeatedLiquidFeedGui = null;
			ClassExtensions.DisposeIfNotNothing(mMassPercentOfFlashToTotalVapour);
			mMassPercentOfFlashToTotalVapour = null;
			ClassExtensions.DisposeIfNotNothing(mMixedGasFeedGui);
			mMixedGasFeedGui = null;
		}

		private void SetControlsEnabled()
		{
			fraFeedGas.Left = 600;
			fraFeedGas.Visible = false;
			fraFeedLiquid.Left = 600;
			fraFeedLiquid.Visible = false;
			fraGasDrawoff.Left = 600;
			fraGasDrawoff.Visible = false;
			fraLiquidDrawoff.Left = 600;
			fraLiquidDrawoff.Visible = false;
			fraCommon.Left = 600;
			fraCommon.Visible = false;
			cboStreamType.Visible = false;
			lblStreamType.Visible = false;
			lblExistingNozzlePosition.Visible = false;
			txtExistingNozzlePosition.Visible = false;
			if (mMode == eEditMode.emEdit)
			{
				switch (mCurrentTraySpacing.StreamType)
				{
				case CTraySpacing.eStreamType.stFeedLiquid:
					fraFeedLiquid.Visible = true;
					fraFeedLiquid.Left = 8;
					fraFeedLiquid.Top = 112;
					break;
				case CTraySpacing.eStreamType.stFeedGas:
					fraFeedGas.Visible = true;
					fraFeedGas.Left = 8;
					fraFeedGas.Top = 112;
					break;
				case CTraySpacing.eStreamType.stDrawOffLiquid:
					fraLiquidDrawoff.Visible = true;
					fraLiquidDrawoff.Left = 8;
					fraLiquidDrawoff.Top = 112;
					break;
				case CTraySpacing.eStreamType.stDrawOffGas:
					fraGasDrawoff.Visible = true;
					fraGasDrawoff.Left = 8;
					fraGasDrawoff.Top = 112;
					break;
				}
				fraCommon.Left = 8;
				fraCommon.Visible = true;
				cboStreamType.Visible = true;
				lblStreamType.Visible = true;
				if (mCurrentTraySpacing.ExistingNozzle.RawValue)
				{
					lblExistingNozzlePosition.Visible = true;
					txtExistingNozzlePosition.Visible = true;
				}
			}
		}

		private void InitStreamGuiValue()
		{
			if (mCurrentTraySpacing.Stream != null)
			{
				mDiameterGui.Init(mCurrentTraySpacing.Stream.NozzleDiameter, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectLabel(txtDiameter, aUserCanChange: true).ConnectUnitTypeLabel(lblDiameter);
				InternalBase streamInternal = mCurrentTraySpacing.StreamInternal;
				switch (mCurrentTraySpacing.StreamType)
				{
				case CTraySpacing.eStreamType.stFeedLiquid:
				{
					mFeedLiquidTypeGui.Init(streamInternal.InternalType, mErrorHandler).ConnectComboBox(cboFeedLiquidType, cboFeedLiquidType_Leave);
					CFeedLiquid cFeedLiquid = (CFeedLiquid)mCurrentTraySpacing.Stream;
					mLiquidFeedRateGui.Init(cFeedLiquid.LiquidFeedRate, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtLiquidFeedRate, txtLiquidFeedRate_Leave).ConnectUnitTypeLabel(lblLiquidFeedRate);
					mLiquidFeedDensityGui.Init(cFeedLiquid.LiquidFeedDensity, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtLiquidFeedDensity).ConnectUnitTypeLabel(lblLiquidFeedDensity);
					mSuperHeatedLiquidFeedGui.Init(cFeedLiquid.SuperheatedLiquidFeed).ConnectCheckBox(chkSuperheatedLiquidFeed, aInvertValue: false, chkSuperheatedLiquidFeed_CheckStateChanged);
					mMassPercentOfFlashToTotalVapour.Init(cFeedLiquid.MassPercentOfFlashToTotalVapour, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtMassFractionOfFlashToTotalVapour, txtMassFractionOfFlashToTotalVapour_Leave);
					break;
				}
				case CTraySpacing.eStreamType.stFeedGas:
				{
					mFeedGasTypeGui.Init(streamInternal.InternalType, mErrorHandler).ConnectComboBox(cboFeedGasType, cboFeedGasType_Leave);
					CFeedGas cFeedGas = (CFeedGas)mCurrentTraySpacing.Stream;
					mGasFeedRateGui.Init(cFeedGas.GasFeedRate, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtGasFeedRate, txtGasFeedRate_Leave).ConnectUnitTypeLabel(lblGasFeedRate);
					mGasFeedDensityGui.Init(cFeedGas.GasFeedDensity, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtGasFeedDensity, txtGasFeedDensity_Leave).ConnectUnitTypeLabel(lblGasFeedDensity);
					mMixedGasFeedGui.Init(cFeedGas.MixedFeed).ConnectCheckBox(chkMixedFeed, aInvertValue: false, chkMixedFeed_CheckStateChanged);
					break;
				}
				case CTraySpacing.eStreamType.stDrawOffLiquid:
				{
					mDrawoffLiquidTypeGui.Init(streamInternal.InternalType, mErrorHandler).ConnectComboBox(cboDrawOffLiquidType, cboDrawOffLiquidType_Leave);
					CDrawoffLiquid cDrawoffLiquid = (CDrawoffLiquid)mCurrentTraySpacing.Stream;
					mLiquidDrawoffRateGui.Init(cDrawoffLiquid.LiquidDrawoffRate, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtLiquidDrawOffRate, txtLiquidDrawOffRate_Leave).ConnectUnitTypeLabel(lblLiquidDrawOffRate);
					mLiquidDrawOffDensityGui.Init(cDrawoffLiquid.LiquidDrawoffDensity, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtLiquidDrawOffDensity, txtLiquidDrawOffDensity_Leave).ConnectUnitTypeLabel(lblLiquidDrawOffDensity);
					break;
				}
				case CTraySpacing.eStreamType.stDrawOffGas:
				{
					mDrawoffGasTypeGui.Init(streamInternal.InternalType, mErrorHandler).ConnectComboBox(cboDrawOffGasType, cboDrawOffGasType_Leave);
					CDrawoffGas cDrawoffGas = (CDrawoffGas)mCurrentTraySpacing.Stream;
					mGasDrawOffRateGui.Init(cDrawoffGas.GasDrawoffRate, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtGasDrawOffRate, txtGasDrawOffRate_Leave).ConnectUnitTypeLabel(lblGasDrawOffRate);
					mGasDrawoffDensityGui.Init(cDrawoffGas.GasDrawoffDensity, mErrorHandler, CGUIValue.eValueType.vtNumeric).ConnectTextBox(txtGasDrawOffDensity, txtGasDrawOffDensity_Leave).ConnectUnitTypeLabel(lblGasDrawOffDensity);
					break;
				}
				}
			}
		}

		private void cboDrawOffGasType_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void cboDrawOffLiquidType_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void cboFeedGasType_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void cboFeedLiquidType_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void cboPosition_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				cboStreamType.Visible = mCurrentTraySpacing.ExistingNozzle.RawValue | (Operators.CompareString(cboPosition.Text, "0", TextCompare: false) != 0);
				lblStreamType.Visible = cboStreamType.Visible;
			}
		}

		private void cboStreamType_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				fraFeedGas.Visible = false;
				fraFeedLiquid.Visible = false;
				fraGasDrawoff.Visible = false;
				fraLiquidDrawoff.Visible = false;
				fraCommon.Visible = false;
				mCurrentTraySpacing.Init((CTraySpacing.eStreamType)cboStreamType.SelectedIndex);
				InitStreamGuiValue();
				GroupBox groupBox = fraFeedGas;
				if (cboStreamType.SelectedIndex == 1)
				{
					groupBox.Left = 8;
					groupBox.Top = 112;
					groupBox.Visible = true;
				}
				else
				{
					groupBox.Left = 600;
				}
				groupBox = null;
				GroupBox groupBox2 = fraFeedLiquid;
				if (cboStreamType.SelectedIndex == 0)
				{
					groupBox2.Left = 8;
					groupBox2.Top = 112;
					groupBox2.Visible = true;
				}
				else
				{
					groupBox2.Left = 600;
				}
				groupBox2 = null;
				GroupBox groupBox3 = fraGasDrawoff;
				if (cboStreamType.SelectedIndex == 3)
				{
					groupBox3.Left = 8;
					groupBox3.Top = 112;
					groupBox3.Visible = true;
				}
				else
				{
					groupBox3.Left = 600;
				}
				groupBox3 = null;
				GroupBox groupBox4 = fraLiquidDrawoff;
				if (cboStreamType.SelectedIndex == 2)
				{
					groupBox4.Left = 8;
					groupBox4.Top = 112;
					groupBox4.Visible = true;
				}
				else
				{
					groupBox4.Left = 600;
				}
				groupBox4 = null;
				fraCommon.Left = 8;
				fraCommon.Visible = true;
			}
		}

		private void chkExistingNozzle_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				cboPosition.Enabled = chkExistingNozzle.CheckState == CheckState.Unchecked;
				mCurrentTraySpacing.Elevation.IsUserInput = chkExistingNozzle.CheckState == CheckState.Unchecked;
				lblExistingNozzlePosition.Visible = chkExistingNozzle.CheckState != CheckState.Unchecked;
				txtExistingNozzlePosition.Visible = chkExistingNozzle.CheckState != CheckState.Unchecked;
			}
		}

		private void chkMixedFeed_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				DoCalculation();
			}
		}

		private void chkSuperheatedLiquidFeed_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (!mInitializing)
			{
				fraFlash.Visible = chkSuperheatedLiquidFeed.CheckState == CheckState.Checked;
				DoCalculation();
			}
		}

		private void cmdCalculateGasFraction_Click(object eventSender, EventArgs eventArgs)
		{
			FormAccess.FormCalculateGasFraction().Init((CFeedLiquid)mCurrentTraySpacing.Stream);
			FormAccess.FormCalculateGasFraction().ShowDialog();
			CalculateGasFraction();
		}

		private void CalculateGasFraction()
		{
			if (mCurrentTraySpacing.StreamType == CTraySpacing.eStreamType.stFeedLiquid)
			{
				CSection sectionByTrayNumber = mTraySpacingController.GetSectionByTrayNumber(mCurrentTraySpacing.Position.get_RawValue(aForceThrough: false));
				CFluidData fluidData = sectionByTrayNumber.fluidData;
				((CFeedLiquid)mCurrentTraySpacing.Stream).MassPercentOfFlashToTotalVapour.set_RawValue(mdlSulcolGlobals.UnitType.US, 100.0 * ((fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoG.get_RawValue(mdlSulcolGlobals.UnitType.US) - fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoG.get_RawValue(mdlSulcolGlobals.UnitType.US)) / fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoG.get_RawValue(mdlSulcolGlobals.UnitType.US)));
				fluidData = null;
			}
		}

		private void cmdCancel_Click(object eventSender, EventArgs eventArgs)
		{
			mCurrentTraySpacing = null;
			MyUnload();
		}

		private void cmdChangeToGasFeed_Click(object eventSender, EventArgs eventArgs)
		{
			double num = Conversions.ToDouble(txtLiquidFeedRate.Text);
			double num2 = Conversions.ToDouble(txtMassFractionOfFlashToTotalVapour.Text);
			cboStreamType.SelectedIndex = 1;
			cboFeedGasType.SelectedIndex = 1;
			((CFeedGas)mCurrentTraySpacing.Stream).GasFeedRate.set_UnifiedValue(aForceThrough: false, num2 / 100.0 * num);
			chkMixedFeed.CheckState = CheckState.Checked;
			txtGasFeedRate.Focus();
			txtGasFeedDensity.Focus();
		}

		private void cmdOk_Click(object eventSender, EventArgs eventArgs)
		{
			if (!mCurrentTraySpacing.IsInitialized())
			{
				mCurrentTraySpacing = null;
			}
			else if (mTraySpacingController.traySpacings.Contains(mCurrentTraySpacing.id) && mMode == eEditMode.emAdd)
			{
				Interaction.MsgBox("This Stream is allready defined!", MsgBoxStyle.Critical, "Cannot define two same streams.");
				return;
			}
			MyUnload();
		}

		private void MyUnload()
		{
			ClassExtensions.DisposeIfNotNothing(mTraySpacingGui);
			mTraySpacingGui = null;
			ClassExtensions.DisposeIfNotNothing(mPositionGui);
			mPositionGui = null;
			ClassExtensions.DisposeIfNotNothing(mExistingNozzleGuiPositionGui);
			mExistingNozzleGuiPositionGui = null;
			ClassExtensions.DisposeIfNotNothing(mExistingNozzleGui);
			mExistingNozzleGui = null;
			ClassExtensions.DisposeIfNotNothing(mElevationGui);
			mElevationGui = null;
			ClassExtensions.DisposeIfNotNothing(mDiameterGui);
			mDiameterGui = null;
			ClassExtensions.DisposeIfNotNothing(mFeedGasTypeGui);
			mFeedGasTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mFeedLiquidTypeGui);
			mFeedLiquidTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mDrawoffLiquidTypeGui);
			mDrawoffLiquidTypeGui = null;
			ClassExtensions.DisposeIfNotNothing(mLiquidFeedRateGui);
			mLiquidFeedRateGui = null;
			ClassExtensions.DisposeIfNotNothing(mGasFeedRateGui);
			mGasFeedRateGui = null;
			ClassExtensions.DisposeIfNotNothing(mLiquidDrawoffRateGui);
			mLiquidDrawoffRateGui = null;
			ClassExtensions.DisposeIfNotNothing(mGasDrawOffRateGui);
			mGasDrawOffRateGui = null;
			ClassExtensions.DisposeIfNotNothing(mLiquidFeedDensityGui);
			mLiquidFeedDensityGui = null;
			ClassExtensions.DisposeIfNotNothing(mGasFeedDensityGui);
			mGasFeedDensityGui = null;
			ClassExtensions.DisposeIfNotNothing(mLiquidDrawOffDensityGui);
			mLiquidDrawOffDensityGui = null;
			ClassExtensions.DisposeIfNotNothing(mGasDrawoffDensityGui);
			mGasDrawoffDensityGui = null;
			ClassExtensions.DisposeIfNotNothing(mSuperHeatedLiquidFeedGui);
			mSuperHeatedLiquidFeedGui = null;
			ClassExtensions.DisposeIfNotNothing(mMassPercentOfFlashToTotalVapour);
			mMassPercentOfFlashToTotalVapour = null;
			ClassExtensions.DisposeIfNotNothing(mMixedGasFeedGui);
			mMixedGasFeedGui = null;
			Hide();
		}

		private void cmdSetDefaultLiquidFeedType_Click(object eventSender, EventArgs eventArgs)
		{
			CSection sectionByTrayNumber = mTraySpacingController.GetSectionByTrayNumber(mCurrentTraySpacing.Position.get_RawValue(aForceThrough: false));
			if (sectionByTrayNumber == null)
			{
				return;
			}
			CFeedLiquid cFeedLiquid = (CFeedLiquid)mCurrentTraySpacing.Stream;
			if (cFeedLiquid.SuperheatedLiquidFeed.RawValue)
			{
				if (cFeedLiquid.LiquidFeedRate.get_RawValue(mdlSulcolGlobals.UnitType.US) / sectionByTrayNumber.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowL.get_RawValue(mdlSulcolGlobals.UnitType.US) < 0.2)
				{
					mCurrentTraySpacing.StreamInternal.InternalType.RawValue = "LDP";
					return;
				}
				mCurrentTraySpacing.StreamInternal.InternalType.RawValue = "LTS";
				mCurrentTraySpacing.StreamInternal.InternalType.WarningMessage = "If feed is splitted in column LTH is requiered.";
				return;
			}
			double maxClearanceLength = mdlInternalsCalc.GetMaxClearanceLength(sectionByTrayNumber);
			switch (sectionByTrayNumber.TrayGeometryData.NumberOfPasses.get_RawValue(aForceThrough: false))
			{
			case 1:
			case 2:
				if (maxClearanceLength < 1500.0)
				{
					mCurrentTraySpacing.StreamInternal.InternalType.RawValue = "LTE";
				}
				else
				{
					mCurrentTraySpacing.StreamInternal.InternalType.RawValue = "LTS";
				}
				break;
			case 3:
			case 4:
				if (maxClearanceLength < 1500.0)
				{
					mCurrentTraySpacing.StreamInternal.InternalType.RawValue = "LTT";
				}
				else
				{
					mCurrentTraySpacing.StreamInternal.InternalType.RawValue = "LTH";
				}
				break;
			}
		}

		private void FormInit()
		{
			mErrorHandler = mdlSulcolGlobals.NewErrorhandlerByUseDotNetErrorproviderStrategy(epError, epWarning);
		}

		private void FillPositionCombo()
		{
			cboPosition.Items.Clear();
			Collection trays = mdlSulcolGlobals.gProject.SectionController.Trays;
			cboPosition.Items.Add(Conversions.ToString(0));
			Support.SetItemData(cboPosition, 0, 0);
			checked
			{
				short num4 = default(short);
				for (short num = (short)trays.Count; num >= 1; num = (short)unchecked(num + -1))
				{
					short num2 = Conversions.ToShort(Operators.SubtractObject(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(trays[num], null, "TrayGeometryData", new object[0], null, null, null), null, "numberOfTrays", new object[0], null, null, null), null, "RawValue", new object[0], null, null, null), 1));
					for (short num3 = 1; num3 <= num2; num3 = (short)unchecked(num3 + 1))
					{
						num4 = (short)(num4 + 1);
						cboPosition.Items.Insert(0, Conversions.ToString(unchecked((int)num4)) + "-" + Conversions.ToString(num4 + 1));
						Support.SetItemData(cboPosition, 0, num4);
					}
					num4 = (short)(num4 + 1);
				}
			}
		}

		private void FillStreamTypeCombo()
		{
			cboStreamType.Items.Clear();
			cboStreamType.Items.Add("Liquid Feed");
			cboStreamType.Items.Add("Gas Feed");
			cboStreamType.Items.Add("Liquid DrawOff");
			cboStreamType.Items.Add("Gas DrawOff");
		}

		private void FillFeedLiquidCombo()
		{
			cboFeedLiquidType.Items.Clear();
			cboFeedLiquidType.Items.Add("LTE");
			cboFeedLiquidType.Items.Add("LDP");
			cboFeedLiquidType.Items.Add("LTT");
			cboFeedLiquidType.Items.Add("LTS");
			cboFeedLiquidType.Items.Add("LTH");
			cboFeedLiquidType.Items.Add("NONE");
			if (mFeedLiquidTypeGui != null)
			{
				mFeedLiquidTypeGui.ReInit();
			}
		}

		private void FillFeedGasCombo()
		{
			cboFeedGasType.Items.Clear();
			cboFeedGasType.Items.Add("GD");
			cboFeedGasType.Items.Add("GDP");
			cboFeedGasType.Items.Add("GIG");
			cboFeedGasType.Items.Add("GIO");
			cboFeedGasType.Items.Add("GIV");
			cboFeedGasType.Items.Add("NONE");
			if (mFeedGasTypeGui != null)
			{
				mFeedGasTypeGui.ReInit();
			}
		}

		private void FillDrawOffLiquidCombo()
		{
			cboDrawOffLiquidType.Items.Clear();
			cboDrawOffLiquidType.Items.Add("DCTrap");
			cboDrawOffLiquidType.Items.Add("NONE");
			if (mDrawoffLiquidTypeGui != null)
			{
				mDrawoffLiquidTypeGui.ReInit();
			}
		}

		private void FillDrawOffGasCombo()
		{
			cboDrawOffGasType.Items.Clear();
			cboDrawOffGasType.Items.Add("GO");
			cboDrawOffGasType.Items.Add("GOG");
			cboDrawOffGasType.Items.Add("NONE");
			if (mDrawoffGasTypeGui != null)
			{
				mDrawoffGasTypeGui.ReInit();
			}
		}

		private void frmTrayStreamDefinition_Disposed(object sender, EventArgs e)
		{
			DisposeGuiValues();
			ClassExtensions.DisposeIfNotNothing(mErrorHandler);
			mErrorHandler = null;
		}

		private void mDiameterGui_CalculationRequired()
		{
			DoCalculation();
		}

		private void mDrawoffGasTypeGui_Click()
		{
			DoCalculation();
		}

		private void mDrawoffLiquidTypeGui_Click()
		{
			DoCalculation();
		}

		private void mElevationGui_CalculationRequired()
		{
			DoCalculation();
		}

		private void mFeedGasTypeGui_Click()
		{
			DoCalculation();
		}

		private void mFeedLiquidTypeGui_Click()
		{
			DoCalculation();
		}

		private void mTraySpacingGui_CalculationRequired()
		{
			DoCalculation();
		}

		private void ValidateInput()
		{
			CSection sectionByTrayNumber = mTraySpacingController.GetSectionByTrayNumber(mCurrentTraySpacing.Position.get_RawValue(aForceThrough: false));
			if (!(mCurrentTraySpacing.Stream != null && sectionByTrayNumber != null))
			{
				return;
			}
			switch (mCurrentTraySpacing.StreamType)
			{
			case CTraySpacing.eStreamType.stFeedLiquid:
			{
				CFeedLiquid cFeedLiquid = (CFeedLiquid)mCurrentTraySpacing.Stream;
				cmdChangeToGasFeed.Visible = false;
				CFeedLiquid cFeedLiquid2 = cFeedLiquid;
				if (cFeedLiquid2.MassPercentOfFlashToTotalVapour.get_RawValue(mdlSulcolGlobals.UnitType.US) >= 15.0)
				{
					cFeedLiquid2.MassPercentOfFlashToTotalVapour.WarningMessage = "Gas fraction too high, mixed gas feed requiered.";
					cmdChangeToGasFeed.Visible = true;
				}
				cFeedLiquid2 = null;
				if (cFeedLiquid.SuperheatedLiquidFeed.RawValue)
				{
					switch (mCurrentTraySpacing.StreamInternal.InternalType.RawValue)
					{
					default:
						mCurrentTraySpacing.StreamInternal.InternalType.WarningMessage = "Not useful for mixed feeds!";
						break;
					case "LDP":
					case "LTH":
					case "LTS":
					case "NONE":
						break;
					}
					double maxFlowL = sectionByTrayNumber.fluidData.GetMaxFlowL();
					if (cFeedLiquid.LiquidFeedRate.SI / maxFlowL > 0.2)
					{
						string rawValue2 = mCurrentTraySpacing.StreamInternal.InternalType.RawValue;
						if (Operators.CompareString(rawValue2, "LDP", TextCompare: false) == 0)
						{
							mCurrentTraySpacing.StreamInternal.InternalType.WarningMessage = "Use LTS, if feed is split in column LTH is required";
						}
					}
					else
					{
						string rawValue3 = mCurrentTraySpacing.StreamInternal.InternalType.RawValue;
						if (Operators.CompareString(rawValue3, "LTS", TextCompare: false) == 0 || Operators.CompareString(rawValue3, "LTH", TextCompare: false) == 0)
						{
							mCurrentTraySpacing.StreamInternal.InternalType.WarningMessage = "Use LDP!";
						}
					}
					break;
				}
				string rawValue4 = mCurrentTraySpacing.StreamInternal.InternalType.RawValue;
				if (Operators.CompareString(rawValue4, "LDP", TextCompare: false) == 0)
				{
					mCurrentTraySpacing.StreamInternal.InternalType.WarningMessage = "For mixed feed only!";
				}
				if (mCurrentTraySpacing.Position.get_RawValue(aForceThrough: false) > 0)
				{
					double maxClearanceLength = mdlInternalsCalc.GetMaxClearanceLength(sectionByTrayNumber);
					if ((maxClearanceLength < 1500.0) & ((Operators.CompareString(mCurrentTraySpacing.StreamInternal.InternalType.RawValue, "LTS", TextCompare: false) == 0) | (Operators.CompareString(mCurrentTraySpacing.StreamInternal.InternalType.RawValue, "LTH", TextCompare: false) == 0)))
					{
						mCurrentTraySpacing.StreamInternal.InternalType.WarningMessage = "LTE or LTT sufficient";
					}
					else if ((maxClearanceLength >= 1500.0) & ((Operators.CompareString(mCurrentTraySpacing.StreamInternal.InternalType.RawValue, "LTE", TextCompare: false) == 0) | (Operators.CompareString(mCurrentTraySpacing.StreamInternal.InternalType.RawValue, "LTT", TextCompare: false) == 0)))
					{
						mCurrentTraySpacing.StreamInternal.InternalType.WarningMessage = "Liquid distribution may be insufficient, consult tray expert";
					}
				}
				break;
			}
			case CTraySpacing.eStreamType.stFeedGas:
			{
				CFeedGas cFeedGas = (CFeedGas)mCurrentTraySpacing.Stream;
				switch (mCurrentTraySpacing.StreamInternal.InternalType.RawValue)
				{
				case "GIV":
				case "GIO":
					mCurrentTraySpacing.StreamInternal.InternalType.WarningMessage = "Choose GD, GDP, GIG or consult tray expert.";
					break;
				case "GD":
					if (cFeedGas.MixedFeed.RawValue)
					{
						mCurrentTraySpacing.StreamInternal.InternalType.WarningMessage = "Use GDP!";
					}
					break;
				}
				break;
			}
			case CTraySpacing.eStreamType.stDrawOffLiquid:
				break;
			case CTraySpacing.eStreamType.stDrawOffGas:
			{
				string rawValue = mCurrentTraySpacing.StreamInternal.InternalType.RawValue;
				if (Operators.CompareString(rawValue, "GO", TextCompare: false) == 0 && ((mCurrentTraySpacing.Stream.NozzleDiameter.get_RawValue(mdlSulcolGlobals.UnitType.US) > mCurrentTraySpacing.traySpacing.get_RawValue(mdlSulcolGlobals.UnitType.US) / 10.0) | (sectionByTrayNumber.TrayGeometryData.Diameter.SI > 2500.0)))
				{
					mCurrentTraySpacing.StreamInternal.InternalType.WarningMessage = "Use GOG!";
				}
				break;
			}
			}
		}

		private void DoCalculation()
		{
			mErrorHandler.ResetErrors(new Control[5] { txtDiameter, cboFeedGasType, cboFeedLiquidType, cboDrawOffGasType, cboDrawOffLiquidType });
			ValidateInput();
			mCurrentTraySpacing.DoCalculation();
			ValidateInput();
		}

		private void txtExistingNozzlePosition_Leave(object eventSender, EventArgs eventArgs)
		{
			cboStreamType.Visible = true;
			lblStreamType.Visible = true;
			if (cboStreamType.SelectedIndex == -1)
			{
				cboStreamType.SelectedIndex = 0;
			}
			DoCalculation();
		}

		private void txtGasDrawOffDensity_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtGasDrawOffRate_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtGasFeedDensity_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtGasFeedRate_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtLiquidDrawOffDensity_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtLiquidDrawOffRate_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtLiquidFeedDensity_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtLiquidFeedRate_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void txtMassFractionOfFlashToTotalVapour_Leave(object eventSender, EventArgs eventArgs)
		{
			DoCalculation();
		}

		private void frmTrayStreamDefinition_FormClosing(object sender, FormClosingEventArgs e)
		{
			mdlSulcolGlobals.Properties.StoreFormSizeAndPosition(this);
			if (e.CloseReason == CloseReason.MdiFormClosing)
			{
				e.Cancel = true;
			}
		}
	}
}
