using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.PowerPacks.Printing.Compatibility.VB6;
using Sulzer.Sultech.Forms;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;

namespace Sulzer.Sultech.SultechFramework
{
	[StandardModule]
	internal sealed class mdlGLOBAL
	{
		[SpecialName]
		private static string _0024STATIC_0024get_APPLICATION_TITLE_002400E_0024title;

		public static string APPLICATION_VERSION
		{
			get
			{
				Version version = Assembly.GetExecutingAssembly().GetName().Version;
				return $"{version.Major}.{version.Minor}";
			}
		}

		public static string APPLICATION_VERSION_LONG
		{
			get
			{
				Version version = Assembly.GetExecutingAssembly().GetName().Version;
				return $"{version.Major}.{version.Minor}.{version.MinorRevision}";
			}
		}

		public static string APPLICATION_TITLE
		{
			get
			{
				if (string.IsNullOrEmpty(_0024STATIC_0024get_APPLICATION_TITLE_002400E_0024title))
				{
					Assembly executingAssembly = Assembly.GetExecutingAssembly();
					Attribute[] customAttributes = Attribute.GetCustomAttributes(executingAssembly, typeof(AssemblyTitleAttribute));
					int num = 0;
					if (num < customAttributes.Length)
					{
						Attribute attribute = customAttributes[num];
						_0024STATIC_0024get_APPLICATION_TITLE_002400E_0024title = ((AssemblyTitleAttribute)attribute).Title;
					}
				}
				return _0024STATIC_0024get_APPLICATION_TITLE_002400E_0024title;
			}
		}

		[DllImport("shell32.dll", CharSet = CharSet.Ansi, EntryPoint = "ShellExecuteA", ExactSpelling = true, SetLastError = true)]
		public static extern int ShellExecute(int hWnd, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpOperation, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpFile, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpParameters, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpDirectory, int nShowCmd);

		[STAThread]
		public static void Main()
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			frmSplash frmSplash = default(frmSplash);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
					{
						num = 1;
						Printer printer = new Printer();
						goto IL_0009;
					}
					case 408:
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
									goto IL_0011;
								case 4:
									goto IL_0019;
								case 5:
									goto IL_0021;
								case 6:
									goto IL_0029;
								case 7:
									goto IL_0031;
								case 8:
									goto IL_0039;
								case 9:
									goto IL_0041;
								case 10:
									goto IL_004f;
								case 11:
									goto IL_0068;
								case 12:
									goto IL_0073;
								case 13:
									goto IL_007f;
								case 14:
									goto IL_0089;
								case 15:
									goto IL_008f;
								case 16:
									goto IL_009a;
								case 17:
									goto IL_00a3;
								case 19:
									goto IL_00b3;
								case 20:
									goto end_IL_0000_2;
								case 24:
									num = 24;
									Interaction.MsgBox(Conversions.ToString(Information.Err().Number) + ": " + Information.Err().Description, MsgBoxStyle.Critical, "An unexpected error occured");
									goto case 25;
								case 25:
									num = 25;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 18:
								case 21:
								case 22:
								case 23:
								case 26:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_00b3:
						num = 19;
						break;
						IL_0009:
						num = 2;
						mdlPackingCalc.init_pack();
						goto IL_0011;
						IL_0011:
						num = 3;
						mdlPackingCalc.init_material();
						goto IL_0019;
						IL_0019:
						num = 4;
						mdlInternalsCalc.init_distributor();
						goto IL_0021;
						IL_0021:
						num = 5;
						mdlInternalsCalc.init_collector();
						goto IL_0029;
						IL_0029:
						num = 6;
						mdlInternalsCalc.init_support();
						goto IL_0031;
						IL_0031:
						num = 7;
						mdlInternalsCalc.init_accessory();
						goto IL_0039;
						IL_0039:
						num = 8;
						mdlInternalsCalc.messages();
						goto IL_0041;
						IL_0041:
						num = 9;
						mdlSulcolGlobals.gProject = new CProject();
						goto IL_004f;
						IL_004f:
						num = 10;
						frmSplash = (frmSplash)CFormsFactory.Instance["frmSplash"];
						goto IL_0068;
						IL_0068:
						num = 11;
						frmSplash.ShowDialog();
						goto IL_0073;
						IL_0073:
						num = 12;
						if (!frmSplash.LoadMain)
						{
							goto end_IL_0000_3;
						}
						goto IL_007f;
						IL_007f:
						num = 13;
						frmSplash.Close();
						goto IL_0089;
						IL_0089:
						num = 14;
						frmSplash = null;
						goto IL_008f;
						IL_008f:
						num = 15;
						if (FormAccess.FormMain() != null)
						{
							goto IL_009a;
						}
						goto IL_00b3;
						IL_009a:
						num = 16;
						Application.EnableVisualStyles();
						goto IL_00a3;
						IL_00a3:
						num = 17;
						Application.Run(FormAccess.FormMain());
						goto end_IL_0000_3;
						end_IL_0000_2:
						break;
					}
					num = 20;
					MessageBox.Show("The main form could not be built. Program closing.", "DEBUG");
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 408;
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

		private static bool code_is_ok()
		{
			bool flag = default(bool);
			try
			{
				flag = true;
				object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("CTcheckProgAccess.clsCTsec"));
				flag = Conversions.ToBoolean(NewLateBinding.LateGet(objectValue, null, "checkProgAccess", new object[0], null, null, null));
				if (!flag)
				{
					throw new Exception();
				}
				return flag;
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				Interaction.MsgBox("Illegal start of program! Please contact program owner or connect to the company-network.", MsgBoxStyle.Critical, "Warning");
				ProjectData.EndApp();
				ProjectData.ClearProjectError();
				return flag;
			}
		}
	}
}
