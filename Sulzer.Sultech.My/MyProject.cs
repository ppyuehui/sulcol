using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Forms;
using Sulzer.Sultech.SultechFramework.Test;
using Sulzer.Sultech.Test;

namespace Sulzer.Sultech.My
{
	[HideModuleName]
	[GeneratedCode("MyTemplate", "8.0.0.0")]
	[StandardModule]
	internal sealed class MyProject
	{
		[EditorBrowsable(EditorBrowsableState.Never)]
		[MyGroupCollection("System.Windows.Forms.Form", "Create__Instance__", "Dispose__Instance__", "My.MyProject.Forms")]
		internal sealed class MyForms
		{
			public dlgBaffleDefaults m_dlgBaffleDefaults;

			public Form1 m_Form1;

			public frmAbout m_frmAbout;

			public frmCalculatedOutput m_frmCalculatedOutput;

			public frmCalculateGasFraction m_frmCalculateGasFraction;

			public frmCalculateVaporDensity m_frmCalculateVaporDensity;

			public frmCapacityDiagram m_frmCapacityDiagram;

			public frmCartridgeDetails m_frmCartridgeDetails;

			public frmColConfigurator m_frmColConfigurator;

			public frmDisclaimer m_frmDisclaimer;

			public frmExportRTF m_frmExportRTF;

			public frmFormsFactoryTest m_frmFormsFactoryTest;

			public frmGrid m_frmGrid;

			public frmInfoTag m_frmInfoTag;

			public frmMain m_frmMain;

			public frmOverviewPicture m_frmOverviewPicture;

			public frmPackingGeomDetails m_frmPackingGeomDetails;

			public frmPerformance m_frmPerformance;

			public frmPreferences m_frmPreferences;

			public frmPro2 m_frmPro2;

			public frmProjektInfo m_frmProjektInfo;

			public frmPumparound m_frmPumparound;

			public frmSketch m_frmSketch;

			public frmSplash m_frmSplash;

			public frmSpoutAreaDesign m_frmSpoutAreaDesign;

			public frmSwept m_frmSwept;

			public frmTest m_frmTest;

			public frmTrayGeomDetails m_frmTrayGeomDetails;

			public frmTrayStreamsOverview m_frmTrayStreamsOverview;

			[ThreadStatic]
			private static Hashtable m_FormBeingCreated;

			public dlgBaffleDefaults dlgBaffleDefaults
			{
				get
				{
					m_dlgBaffleDefaults = Create__Instance__(m_dlgBaffleDefaults);
					return m_dlgBaffleDefaults;
				}
				set
				{
					if (value != m_dlgBaffleDefaults)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_dlgBaffleDefaults);
					}
				}
			}

			public Form1 Form1
			{
				get
				{
					m_Form1 = Create__Instance__(m_Form1);
					return m_Form1;
				}
				set
				{
					if (value != m_Form1)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_Form1);
					}
				}
			}

			public frmAbout frmAbout
			{
				get
				{
					m_frmAbout = Create__Instance__(m_frmAbout);
					return m_frmAbout;
				}
				set
				{
					if (value != m_frmAbout)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmAbout);
					}
				}
			}

			public frmCalculatedOutput frmCalculatedOutput
			{
				get
				{
					m_frmCalculatedOutput = Create__Instance__(m_frmCalculatedOutput);
					return m_frmCalculatedOutput;
				}
				set
				{
					if (value != m_frmCalculatedOutput)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmCalculatedOutput);
					}
				}
			}

			public frmCalculateGasFraction frmCalculateGasFraction
			{
				get
				{
					m_frmCalculateGasFraction = Create__Instance__(m_frmCalculateGasFraction);
					return m_frmCalculateGasFraction;
				}
				set
				{
					if (value != m_frmCalculateGasFraction)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmCalculateGasFraction);
					}
				}
			}

			public frmCalculateVaporDensity frmCalculateVaporDensity
			{
				get
				{
					m_frmCalculateVaporDensity = Create__Instance__(m_frmCalculateVaporDensity);
					return m_frmCalculateVaporDensity;
				}
				set
				{
					if (value != m_frmCalculateVaporDensity)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmCalculateVaporDensity);
					}
				}
			}

			public frmCapacityDiagram frmCapacityDiagram
			{
				get
				{
					m_frmCapacityDiagram = Create__Instance__(m_frmCapacityDiagram);
					return m_frmCapacityDiagram;
				}
				set
				{
					if (value != m_frmCapacityDiagram)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmCapacityDiagram);
					}
				}
			}

			public frmCartridgeDetails frmCartridgeDetails
			{
				get
				{
					m_frmCartridgeDetails = Create__Instance__(m_frmCartridgeDetails);
					return m_frmCartridgeDetails;
				}
				set
				{
					if (value != m_frmCartridgeDetails)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmCartridgeDetails);
					}
				}
			}

			public frmColConfigurator frmColConfigurator
			{
				get
				{
					m_frmColConfigurator = Create__Instance__(m_frmColConfigurator);
					return m_frmColConfigurator;
				}
				set
				{
					if (value != m_frmColConfigurator)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmColConfigurator);
					}
				}
			}

			public frmDisclaimer frmDisclaimer
			{
				get
				{
					m_frmDisclaimer = Create__Instance__(m_frmDisclaimer);
					return m_frmDisclaimer;
				}
				set
				{
					if (value != m_frmDisclaimer)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmDisclaimer);
					}
				}
			}

			public frmExportRTF frmExportRTF
			{
				get
				{
					m_frmExportRTF = Create__Instance__(m_frmExportRTF);
					return m_frmExportRTF;
				}
				set
				{
					if (value != m_frmExportRTF)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmExportRTF);
					}
				}
			}

			public frmFormsFactoryTest frmFormsFactoryTest
			{
				get
				{
					m_frmFormsFactoryTest = Create__Instance__(m_frmFormsFactoryTest);
					return m_frmFormsFactoryTest;
				}
				set
				{
					if (value != m_frmFormsFactoryTest)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmFormsFactoryTest);
					}
				}
			}

			public frmGrid frmGrid
			{
				get
				{
					m_frmGrid = Create__Instance__(m_frmGrid);
					return m_frmGrid;
				}
				set
				{
					if (value != m_frmGrid)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmGrid);
					}
				}
			}

			public frmInfoTag frmInfoTag
			{
				get
				{
					m_frmInfoTag = Create__Instance__(m_frmInfoTag);
					return m_frmInfoTag;
				}
				set
				{
					if (value != m_frmInfoTag)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmInfoTag);
					}
				}
			}

			public frmMain frmMain
			{
				get
				{
					m_frmMain = Create__Instance__(m_frmMain);
					return m_frmMain;
				}
				set
				{
					if (value != m_frmMain)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmMain);
					}
				}
			}

			public frmOverviewPicture frmOverviewPicture
			{
				get
				{
					m_frmOverviewPicture = Create__Instance__(m_frmOverviewPicture);
					return m_frmOverviewPicture;
				}
				set
				{
					if (value != m_frmOverviewPicture)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmOverviewPicture);
					}
				}
			}

			public frmPackingGeomDetails frmPackingGeomDetails
			{
				get
				{
					m_frmPackingGeomDetails = Create__Instance__(m_frmPackingGeomDetails);
					return m_frmPackingGeomDetails;
				}
				set
				{
					if (value != m_frmPackingGeomDetails)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmPackingGeomDetails);
					}
				}
			}

			public frmPerformance frmPerformance
			{
				get
				{
					m_frmPerformance = Create__Instance__(m_frmPerformance);
					return m_frmPerformance;
				}
				set
				{
					if (value != m_frmPerformance)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmPerformance);
					}
				}
			}

			public frmPreferences frmPreferences
			{
				get
				{
					m_frmPreferences = Create__Instance__(m_frmPreferences);
					return m_frmPreferences;
				}
				set
				{
					if (value != m_frmPreferences)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmPreferences);
					}
				}
			}

			public frmPro2 frmPro2
			{
				get
				{
					m_frmPro2 = Create__Instance__(m_frmPro2);
					return m_frmPro2;
				}
				set
				{
					if (value != m_frmPro2)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmPro2);
					}
				}
			}

			public frmProjektInfo frmProjektInfo
			{
				get
				{
					m_frmProjektInfo = Create__Instance__(m_frmProjektInfo);
					return m_frmProjektInfo;
				}
				set
				{
					if (value != m_frmProjektInfo)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmProjektInfo);
					}
				}
			}

			public frmPumparound frmPumparound
			{
				get
				{
					m_frmPumparound = Create__Instance__(m_frmPumparound);
					return m_frmPumparound;
				}
				set
				{
					if (value != m_frmPumparound)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmPumparound);
					}
				}
			}

			public frmSketch frmSketch
			{
				get
				{
					m_frmSketch = Create__Instance__(m_frmSketch);
					return m_frmSketch;
				}
				set
				{
					if (value != m_frmSketch)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmSketch);
					}
				}
			}

			public frmSplash frmSplash
			{
				get
				{
					m_frmSplash = Create__Instance__(m_frmSplash);
					return m_frmSplash;
				}
				set
				{
					if (value != m_frmSplash)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmSplash);
					}
				}
			}

			public frmSpoutAreaDesign frmSpoutAreaDesign
			{
				get
				{
					m_frmSpoutAreaDesign = Create__Instance__(m_frmSpoutAreaDesign);
					return m_frmSpoutAreaDesign;
				}
				set
				{
					if (value != m_frmSpoutAreaDesign)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmSpoutAreaDesign);
					}
				}
			}

			public frmSwept frmSwept
			{
				get
				{
					m_frmSwept = Create__Instance__(m_frmSwept);
					return m_frmSwept;
				}
				set
				{
					if (value != m_frmSwept)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmSwept);
					}
				}
			}

			public frmTest frmTest
			{
				get
				{
					m_frmTest = Create__Instance__(m_frmTest);
					return m_frmTest;
				}
				set
				{
					if (value != m_frmTest)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmTest);
					}
				}
			}

			public frmTrayGeomDetails frmTrayGeomDetails
			{
				get
				{
					m_frmTrayGeomDetails = Create__Instance__(m_frmTrayGeomDetails);
					return m_frmTrayGeomDetails;
				}
				set
				{
					if (value != m_frmTrayGeomDetails)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmTrayGeomDetails);
					}
				}
			}

			public frmTrayStreamsOverview frmTrayStreamsOverview
			{
				get
				{
					m_frmTrayStreamsOverview = Create__Instance__(m_frmTrayStreamsOverview);
					return m_frmTrayStreamsOverview;
				}
				set
				{
					if (value != m_frmTrayStreamsOverview)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						Dispose__Instance__(ref m_frmTrayStreamsOverview);
					}
				}
			}

			[DebuggerHidden]
			private static T Create__Instance__<T>(T Instance) where T : Form, new()
			{
				//Discarded unreachable code: IL_00dc
				if (Instance == null || Instance.IsDisposed)
				{
					if (m_FormBeingCreated != null)
					{
						if (m_FormBeingCreated.ContainsKey(typeof(T)))
						{
							throw new InvalidOperationException(Utils.GetResourceString("WinForms_RecursiveFormCreate"));
						}
					}
					else
					{
						m_FormBeingCreated = new Hashtable();
					}
					m_FormBeingCreated.Add(typeof(T), null);
					try
					{
						return new T();
					}
					catch (TargetInvocationException ex) when (((Func<bool>)delegate
					{
						// Could not convert BlockContainer to single expression
						ProjectData.SetProjectError(ex);
						return ex.InnerException != null;
					}).Invoke())
					{
						string resourceString = Utils.GetResourceString("WinForms_SeeInnerException", ex.InnerException.Message);
						throw new InvalidOperationException(resourceString, ex.InnerException);
					}
					finally
					{
						m_FormBeingCreated.Remove(typeof(T));
					}
				}
				return Instance;
			}

			[DebuggerHidden]
			private void Dispose__Instance__<T>(ref T instance) where T : Form
			{
				instance.Dispose();
				instance = null;
			}

			[DebuggerHidden]
			[EditorBrowsable(EditorBrowsableState.Never)]
			public MyForms()
			{
			}

			[EditorBrowsable(EditorBrowsableState.Never)]
			public override bool Equals(object o)
			{
				return base.Equals(RuntimeHelpers.GetObjectValue(o));
			}

			[EditorBrowsable(EditorBrowsableState.Never)]
			public override int GetHashCode()
			{
				return base.GetHashCode();
			}

			[EditorBrowsable(EditorBrowsableState.Never)]
			internal new Type GetType()
			{
				return typeof(MyForms);
			}

			[EditorBrowsable(EditorBrowsableState.Never)]
			public override string ToString()
			{
				return base.ToString();
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")]
		internal sealed class MyWebServices
		{
			[DebuggerHidden]
			[EditorBrowsable(EditorBrowsableState.Never)]
			public override bool Equals(object o)
			{
				return base.Equals(RuntimeHelpers.GetObjectValue(o));
			}

			[DebuggerHidden]
			[EditorBrowsable(EditorBrowsableState.Never)]
			public override int GetHashCode()
			{
				return base.GetHashCode();
			}

			[DebuggerHidden]
			[EditorBrowsable(EditorBrowsableState.Never)]
			internal new Type GetType()
			{
				return typeof(MyWebServices);
			}

			[DebuggerHidden]
			[EditorBrowsable(EditorBrowsableState.Never)]
			public override string ToString()
			{
				return base.ToString();
			}

			[DebuggerHidden]
			private static T Create__Instance__<T>(T instance) where T : new()
			{
				if (instance == null)
				{
					return new T();
				}
				return instance;
			}

			[DebuggerHidden]
			private void Dispose__Instance__<T>(ref T instance)
			{
				instance = default(T);
			}

			[EditorBrowsable(EditorBrowsableState.Never)]
			[DebuggerHidden]
			public MyWebServices()
			{
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[ComVisible(false)]
		internal sealed class ThreadSafeObjectProvider<T> where T : new()
		{
			[CompilerGenerated]
			[ThreadStatic]
			private static T m_ThreadStaticValue;

			internal T GetInstance
			{
				[DebuggerHidden]
				get
				{
					if (m_ThreadStaticValue == null)
					{
						m_ThreadStaticValue = new T();
					}
					return m_ThreadStaticValue;
				}
			}

			[DebuggerHidden]
			[EditorBrowsable(EditorBrowsableState.Never)]
			public ThreadSafeObjectProvider()
			{
			}
		}

		private static readonly ThreadSafeObjectProvider<MyComputer> m_ComputerObjectProvider = new ThreadSafeObjectProvider<MyComputer>();

		private static readonly ThreadSafeObjectProvider<MyApplication> m_AppObjectProvider = new ThreadSafeObjectProvider<MyApplication>();

		private static readonly ThreadSafeObjectProvider<User> m_UserObjectProvider = new ThreadSafeObjectProvider<User>();

		private static ThreadSafeObjectProvider<MyForms> m_MyFormsObjectProvider = new ThreadSafeObjectProvider<MyForms>();

		private static readonly ThreadSafeObjectProvider<MyWebServices> m_MyWebServicesObjectProvider = new ThreadSafeObjectProvider<MyWebServices>();

		[HelpKeyword("My.Computer")]
		internal static MyComputer Computer
		{
			[DebuggerHidden]
			get
			{
				return m_ComputerObjectProvider.GetInstance;
			}
		}

		[HelpKeyword("My.Application")]
		internal static MyApplication Application
		{
			[DebuggerHidden]
			get
			{
				return m_AppObjectProvider.GetInstance;
			}
		}

		[HelpKeyword("My.User")]
		internal static User User
		{
			[DebuggerHidden]
			get
			{
				return m_UserObjectProvider.GetInstance;
			}
		}

		[HelpKeyword("My.Forms")]
		internal static MyForms Forms
		{
			[DebuggerHidden]
			get
			{
				return m_MyFormsObjectProvider.GetInstance;
			}
		}

		[HelpKeyword("My.WebServices")]
		internal static MyWebServices WebServices
		{
			[DebuggerHidden]
			get
			{
				return m_MyWebServicesObjectProvider.GetInstance;
			}
		}
	}
}
