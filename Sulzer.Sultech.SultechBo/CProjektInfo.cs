using System;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Forms;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.My;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CProjektInfo : ISerializable
	{
		private const string DATE_FORMA_STRING = "d-MMM-yyyy";

		private string mReference;

		private string mProjectNumber;

		private short mColumnNumber;

		private string mServiceName;

		private string mItem;

		private DateTime mDateModified;

		private string mNotes;

		private string mNotes2;

		private string mEnigineerName;

		private string mAppName;

		private double mVersionNumber;

		private string mCustomer;

		private bool mFinalDesign;

		private CValue mTotalPressureDifference;

		private CValue mTotalPressureDifferenceWithInternals;

		private UnitAdapter mTotalPressureDifferenceAdapter;

		private UnitAdapter mTotalPressureDifferenceWithInternalsAdapter;

		private CValue mTopPressure;

		private UnitAdapter mTopPressureAdapter;

		[AccessedThroughProperty("mUnitSelector")]
		private CIntegerValue _mUnitSelector;

		[AccessedThroughProperty("mNoNTS_HETP")]
		private CBoolValue _mNoNTS_HETP;

		private virtual CIntegerValue mUnitSelector
		{
			get
			{
				return _mUnitSelector;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CIntegerValue.ChangedEventHandler obj = mUnitSelector_Changed;
				if (_mUnitSelector != null)
				{
					_mUnitSelector.Changed -= obj;
				}
				_mUnitSelector = value;
				if (_mUnitSelector != null)
				{
					_mUnitSelector.Changed += obj;
				}
			}
		}

		private virtual CBoolValue mNoNTS_HETP
		{
			get
			{
				return _mNoNTS_HETP;
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CBoolValue.ChangedEventHandler obj = mNoNTS_HETP_Changed;
				if (_mNoNTS_HETP != null)
				{
					_mNoNTS_HETP.Changed -= obj;
				}
				_mNoNTS_HETP = value;
				if (_mNoNTS_HETP != null)
				{
					_mNoNTS_HETP.Changed += obj;
				}
			}
		}

		public string AppName
		{
			get
			{
				return mAppName;
			}
			set
			{
				mAppName = value;
			}
		}

		public string VersionNumber
		{
			get
			{
				return Conversions.ToString(mVersionNumber);
			}
			set
			{
				double.TryParse(value, out mVersionNumber);
			}
		}

		public string EngineerName
		{
			get
			{
				return mEnigineerName;
			}
			set
			{
				mEnigineerName = value;
			}
		}

		public string Reference
		{
			get
			{
				return mReference;
			}
			set
			{
				mReference = value;
			}
		}

		public string ProjectNumber
		{
			get
			{
				return mProjectNumber;
			}
			set
			{
				mProjectNumber = value;
			}
		}

		public string ColumnNumber
		{
			get
			{
				return Conversions.ToString((int)mColumnNumber);
			}
			set
			{
				short.TryParse(value, out mColumnNumber);
			}
		}

		public string Item
		{
			get
			{
				return mItem;
			}
			set
			{
				mItem = value;
			}
		}

		public string Customer
		{
			get
			{
				return mCustomer;
			}
			set
			{
				mCustomer = value;
			}
		}

		public string DateModified
		{
			get
			{
				return Strings.Format(mDateModified, "d-MMM-yyyy");
			}
			set
			{
				mDateModified = Conversions.ToDate(value);
			}
		}

		public string Notes
		{
			get
			{
				return Regex.Replace(mNotes, "[\\n]", "; ");
			}
			set
			{
				mNotes = value;
			}
		}

		public string Notes2
		{
			get
			{
				return mNotes2;
			}
			set
			{
				mNotes2 = value;
			}
		}

		public string ServiceName
		{
			get
			{
				return mServiceName;
			}
			set
			{
				mServiceName = value;
			}
		}

		public bool FinalDesign
		{
			get
			{
				return mFinalDesign;
			}
			set
			{
				mFinalDesign = value;
			}
		}

		public UnitAdapter TotalPressureDifferenceWithInternalsDisp => mTotalPressureDifferenceWithInternalsAdapter;

		public UnitAdapter TotalPressureDifferenceDisp => mTotalPressureDifferenceAdapter;

		public UnitAdapter TopPressureDisp => mTopPressureAdapter;

		public CValue TotalPressureDifferenceWithInternals => mTotalPressureDifferenceWithInternals;

		public CValue TotalPressureDifference => mTotalPressureDifference;

		public CValue TopPressure => mTopPressure;

		public CIntegerValue UnitSelector => mUnitSelector;

		public CBoolValue NoNTS_HETP => mNoNTS_HETP;

		private void ClassTerminate()
		{
			mTotalPressureDifference = null;
			mTotalPressureDifferenceAdapter = null;
			mTopPressure = null;
			mTopPressureAdapter = null;
			mTotalPressureDifferenceWithInternals = null;
			mTotalPressureDifferenceWithInternalsAdapter = null;
			mUnitSelector = null;
		}

		protected override void Finalize()
		{
			ClassTerminate();
			base.Finalize();
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			mReference = Conversions.ToString(cXmlSerializer.ReadField("Reference"));
			mProjectNumber = Conversions.ToString(cXmlSerializer.ReadField("ProjectNumber"));
			mColumnNumber = Conversions.ToShort(cXmlSerializer.ReadField("ColumnNumber"));
			mServiceName = Conversions.ToString(cXmlSerializer.ReadField("ServiceName"));
			mItem = Conversions.ToString(cXmlSerializer.ReadField("Item"));
			mDateModified = Conversions.ToDate(cXmlSerializer.ReadField("DateModified"));
			mNotes = Conversions.ToString(cXmlSerializer.ReadField("Notes"));
			mNotes2 = Conversions.ToString(cXmlSerializer.ReadField("Notes2"));
			mEnigineerName = Conversions.ToString(cXmlSerializer.ReadField("EngineerName"));
			mAppName = Conversions.ToString(cXmlSerializer.ReadField("AppName"));
			mVersionNumber = Conversions.ToDouble(cXmlSerializer.ReadField("VersionNumber"));
			mCustomer = Conversions.ToString(cXmlSerializer.ReadField("Customer"));
			mFinalDesign = Conversions.ToBoolean(cXmlSerializer.ReadField("FinalDesign"));
			cXmlSerializer.ReadSerializable("TotalPressureDifference", mTotalPressureDifference);
			cXmlSerializer.ReadSerializable("TopPressure", mTopPressure);
			mNoNTS_HETP.RawValue = false;
			cXmlSerializer.ReadSerializable("NoNTS_HETP", mNoNTS_HETP);
			if (mNoNTS_HETP.RawValue)
			{
				mNoNTS_HETP_Changed(mNoNTS_HETP, new ValueChangedEventArgs<bool>(aOldRawValue: false));
			}
			cXmlSerializer = null;
		}

		void ISerializable.Deserialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Deserialize
			this.Deserialize(aXmlSerializer);
		}

		public void Serialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.WriteField("Reference", mReference);
			cXmlSerializer.WriteField("ProjectNumber", mProjectNumber);
			cXmlSerializer.WriteField("ColumnNumber", mColumnNumber);
			cXmlSerializer.WriteField("ServiceName", mServiceName);
			cXmlSerializer.WriteField("Item", mItem);
			cXmlSerializer.WriteField("DateModified", mDateModified);
			cXmlSerializer.WriteField("Notes", mNotes);
			cXmlSerializer.WriteField("Notes2", mNotes2);
			cXmlSerializer.WriteField("EngineerName", mEnigineerName);
			cXmlSerializer.WriteField("AppName", mAppName);
			cXmlSerializer.WriteField("VersionNumber", mVersionNumber);
			cXmlSerializer.WriteField("Customer", mCustomer);
			cXmlSerializer.WriteField("FinalDesign", mFinalDesign);
			cXmlSerializer.WriteSerializable("TotalPressureDifference", mTotalPressureDifference);
			cXmlSerializer.WriteSerializable("TopPressure", mTopPressure);
			cXmlSerializer.WriteSerializable("NoNTS_HETP", mNoNTS_HETP);
			cXmlSerializer.WriteField("ApplicationRevision", Conversions.ToString(MyProject.Application.Info.Version.Major) + "." + Conversions.ToString(MyProject.Application.Info.Version.Minor) + "." + Conversions.ToString(MyProject.Application.Info.Version.Revision));
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		private void ClassInitialize()
		{
			mReference = string.Empty;
			mProjectNumber = string.Empty;
			mColumnNumber = Conversions.ToShort("1");
			mServiceName = string.Empty;
			mItem = string.Empty;
			mDateModified = DateAndTime.Today;
			mNotes = string.Empty;
			mNotes2 = string.Empty;
			mEnigineerName = string.Empty;
			mAppName = MyProject.Application.Info.ProductName;
			mFinalDesign = false;
			mTotalPressureDifference = ValueFactory.CreatePressureValue(0.0, Limit.GREATER_ZERO, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "fixed", "Total column pressure difference__", "Total column pressure difference__");
			mTopPressure = ValueFactory.CreatePressureValue(0.0, Limit.GREATER_ZERO, Limit.BIGGEST_DOUBLE_VALUE, "#0.0", "#0.0", "Top pressure__", "Top pressure__");
			mTotalPressureDifferenceWithInternals = ValueFactory.CreatePressureValue(0.0, Limit.GREATER_ZERO, Limit.BIGGEST_DOUBLE_VALUE, "fixed", "fixed", "Total column pressure difference (with internals)__", "Total column pressure difference (with internals)__");
			mTotalPressureDifferenceAdapter = new UnitAdapter(mTotalPressureDifference, "[mbar]", 1.0, "fixed", "[mmHg]", 1.0, "fixed");
			mTopPressureAdapter = new UnitAdapter(mTopPressure, "[mbar]", 1.0, "fixed", "[mmHg]", 1.0, "fixed");
			mTotalPressureDifferenceWithInternalsAdapter = new UnitAdapter(mTotalPressureDifferenceWithInternals, "[mbar]", 1.0, "fixed", "[mmHg]", 1.0, "fixed");
			mUnitSelector = new CIntegerValue();
			mNoNTS_HETP = new CBoolValue();
		}

		public CProjektInfo()
		{
			ClassInitialize();
		}

		private void mNoNTS_HETP_Changed(object aSender, ValueChangedEventArgs<bool> aEventArgs)
		{
			FormAccess.FormMain().ToolStripButtonNoNtsHetp.Checked = mNoNTS_HETP.RawValue;
			FormAccess.FormMain().ToolStripButtonNoNtsHetp_Click(null, EventArgs.Empty);
		}

		private void mUnitSelector_Changed(object aSender, EventArgs aArgs)
		{
			string aUnitSi;
			string aUnitUS;
			string aUnitUS2;
			double aFactorSi;
			double aFactorUs;
			string aFormatSi;
			string aFormatUs;
			switch (mUnitSelector.get_RawValue(aForceThrough: false))
			{
			case 0:
				aUnitSi = "[mbar]";
				aUnitUS = "[mmHg]";
				aUnitUS2 = "[mmHg]";
				aFactorSi = 1.0;
				aFactorUs = 1.0;
				aFormatSi = "fixed";
				aFormatUs = "fixed";
				break;
			case 1:
				aUnitSi = "[bar]";
				aUnitUS = "[psia]";
				aUnitUS2 = "[psi]";
				aFactorSi = 0.001;
				aFactorUs = 0.019334880123743233;
				aFormatSi = "fixed";
				aFormatUs = "fixed";
				break;
			default:
				aUnitSi = "[mbar]";
				aUnitUS = "[mmHg]";
				aUnitUS2 = "[mmHg]";
				aFactorSi = 1.0;
				aFactorUs = 1.0;
				aFormatSi = "fixed";
				aFormatUs = "fixed";
				break;
			}
			mTopPressureAdapter.SetAdaptionValues(aUnitSi, aFactorSi, aFormatSi, aUnitUS, aFactorUs, aFormatUs);
			mTotalPressureDifferenceAdapter.SetAdaptionValues(aUnitSi, aFactorSi, aFormatSi, aUnitUS2, aFactorUs, aFormatUs);
			mTotalPressureDifferenceWithInternalsAdapter.SetAdaptionValues(aUnitSi, aFactorSi, aFormatSi, aUnitUS2, aFactorUs, aFormatUs);
		}
	}
}
