using System;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Sulzer.Sultech.SultechFramework
{
	[StandardModule]
	internal sealed class modErrorHandling
	{
		public enum TMessageClass
		{
			RT_ERROR = 1,
			APP_ERROR,
			USER_ERROR,
			USER_WARNING,
			USER_INFO
		}

		private const int MAX_USER_ERROR = 65535;

		public const string ERROR_LOGFILE = "DEFAULT.LOG";

		public const string MT_RUNTIME = "VB runtime error";

		public const string MT_MISSING_DATA = "Missing master data: %1!";

		public const string MT_INVALID_INPUT = "Missing input : %1!";

		public static string DEFAULT_MSGBOX_TITLE => mdlGLOBAL.APPLICATION_TITLE + mdlGLOBAL.APPLICATION_VERSION;

		public static bool AlertBox(TMessageClass aMessageClass, string aMessageText, params string[] aArgArray)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			string aText = default(string);
			int num2 = default(int);
			int num3 = default(int);
			short buttons = default(short);
			string aTitle = default(string);
			string[] aArgArray2 = default(string[]);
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
						aText = string.Empty;
						goto IL_0009;
					case 180:
						{
							num2 = num;
							switch (num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0000;
							}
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
								goto IL_0018;
							case 5:
								goto IL_0020;
							case 6:
								goto IL_0025;
							case 7:
								goto IL_0033;
							case 8:
								goto IL_003a;
							case 10:
								goto IL_0042;
							case 11:
								goto IL_0046;
							case 9:
							case 12:
							case 13:
								goto IL_004d;
							case 14:
								goto end_IL_0000_2;
							default:
								goto end_IL_0000;
							case 15:
								goto end_IL_0000_3;
							}
							goto default;
						}
						IL_004d:
						num = 13;
						Interaction.MsgBox(aText, (MsgBoxStyle)buttons, aTitle);
						break;
						IL_0009:
						num = 2;
						aTitle = string.Empty;
						goto IL_0013;
						IL_0013:
						num = 3;
						aArgArray2 = null;
						goto IL_0018;
						IL_0018:
						ProjectData.ClearProjectError();
						num3 = 1;
						goto IL_0020;
						IL_0020:
						num = 5;
						aArgArray2 = aArgArray;
						goto IL_0025;
						IL_0025:
						num = 6;
						GetMessageText(aMessageText, ref aText, ref aTitle, aArgArray2);
						goto IL_0033;
						IL_0033:
						num = 7;
						if (aMessageClass == TMessageClass.USER_INFO)
						{
							goto IL_003a;
						}
						goto IL_0042;
						IL_003a:
						num = 8;
						buttons = 64;
						goto IL_004d;
						IL_0042:
						num = 10;
						goto IL_0046;
						IL_0046:
						num = 11;
						buttons = 48;
						goto IL_004d;
						end_IL_0000_2:
						break;
					}
					num = 14;
					flag = false;
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 180;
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

		public static void ShowErrorMessage(int aErrCode, string aErrSource, string aErrText, params string[] aArgArray)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			string aText = default(string);
			int num2 = default(int);
			int num3 = default(int);
			string aTitle = default(string);
			string[] aArgArray2 = default(string[]);
			short buttons = default(short);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					TMessageClass tMessageClass;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						aText = string.Empty;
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
									goto IL_0013;
								case 4:
									goto IL_0018;
								case 6:
								case 7:
									goto IL_0028;
								case 8:
									goto IL_003e;
								case 9:
									goto IL_0043;
								case 10:
									goto IL_0052;
								case 11:
									goto IL_0058;
								case 13:
									goto IL_0061;
								case 14:
									goto IL_0065;
								case 15:
									goto IL_006b;
								case 16:
									goto IL_0076;
								case 17:
									goto IL_007c;
								case 12:
								case 18:
								case 19:
									goto IL_0083;
								case 20:
									goto IL_0090;
								case 22:
									goto IL_00b3;
								case 23:
									goto end_IL_0000_2;
								case 26:
									num = 26;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 5:
								case 21:
								case 24:
								case 25:
								case 27:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_00b3:
						num = 22;
						break;
						IL_0009:
						num = 2;
						aTitle = string.Empty;
						goto IL_0013;
						IL_0013:
						num = 3;
						aArgArray2 = null;
						goto IL_0018;
						IL_0018:
						num = 4;
						if (aErrCode == 32755)
						{
							goto end_IL_0000_3;
						}
						goto IL_0028;
						IL_0028:
						num = 7;
						if (aErrCode > -2147221504 && aErrCode < -2147155969)
						{
							goto IL_003e;
						}
						goto IL_0061;
						IL_003e:
						num = 8;
						aArgArray2 = aArgArray;
						goto IL_0043;
						IL_0043:
						num = 9;
						GetMessageText(aErrText, ref aText, ref aTitle, aArgArray2);
						goto IL_0052;
						IL_0052:
						num = 10;
						tMessageClass = TMessageClass.APP_ERROR;
						goto IL_0058;
						IL_0058:
						num = 11;
						buttons = 48;
						goto IL_0083;
						IL_0061:
						num = 13;
						goto IL_0065;
						IL_0065:
						num = 14;
						aText = aErrText;
						goto IL_006b;
						IL_006b:
						num = 15;
						aTitle = "VB runtime error";
						goto IL_0076;
						IL_0076:
						num = 16;
						tMessageClass = TMessageClass.RT_ERROR;
						goto IL_007c;
						IL_007c:
						num = 17;
						buttons = 16;
						goto IL_0083;
						IL_0083:
						num = 19;
						if (Strings.Len(aErrSource) > 0)
						{
							goto IL_0090;
						}
						goto IL_00b3;
						IL_0090:
						num = 20;
						Interaction.MsgBox("[" + aErrSource + "]\r" + aText, (MsgBoxStyle)buttons, aTitle);
						goto end_IL_0000_3;
						end_IL_0000_2:
						break;
					}
					num = 23;
					Interaction.MsgBox(aText, (MsgBoxStyle)buttons, aTitle);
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
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		public static void WriteErrorLog(TMessageClass aErrorClass, string aSource, string aMessageText)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			string text = default(string);
			int num2 = default(int);
			int num3 = default(int);
			short num5 = default(short);
			string text2 = default(string);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						text = Strings.Format(DateAndTime.Today, "dd.MM.yyyy") + " " + Strings.Format(DateAndTime.TimeOfDay, "hh:mm:ss");
						goto IL_0036;
					case 518:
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
									goto IL_0036;
								case 4:
								case 6:
									goto IL_004b;
								case 8:
								case 9:
									goto IL_0056;
								case 11:
								case 12:
									goto IL_0062;
								case 3:
								case 7:
								case 10:
								case 13:
								case 14:
									goto IL_006c;
								case 15:
									goto IL_0077;
								case 16:
									goto IL_008a;
								case 17:
									goto IL_0098;
								case 18:
									goto IL_00b5;
								case 19:
									goto IL_00d8;
								case 20:
									goto IL_00f5;
								case 21:
								case 22:
									goto IL_0105;
								case 23:
									goto end_IL_0000_2;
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
								case 24:
								case 26:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_0105:
						num = 22;
						FileSystem.PrintLine(num5, text + text2 + "[" + aSource + "] " + aMessageText);
						break;
						IL_0036:
						num = 2;
						switch (aErrorClass)
						{
						case TMessageClass.RT_ERROR:
							break;
						case TMessageClass.APP_ERROR:
							goto IL_0056;
						default:
							goto IL_0062;
						}
						goto IL_004b;
						IL_0062:
						num = 12;
						text2 = "-Usr-";
						goto IL_006c;
						IL_0056:
						num = 9;
						text2 = "-App-";
						goto IL_006c;
						IL_004b:
						num = 6;
						text2 = "-VB--";
						goto IL_006c;
						IL_006c:
						num = 14;
						num5 = checked((short)FileSystem.FreeFile());
						goto IL_0077;
						IL_0077:
						num = 15;
						FileSystem.FileOpen(num5, "DEFAULT.LOG", OpenMode.Append);
						goto IL_008a;
						IL_008a:
						num = 16;
						if (FileSystem.LOF(num5) == 0)
						{
							goto IL_0098;
						}
						goto IL_0105;
						IL_0098:
						num = 17;
						FileSystem.PrintLine(num5, "---------------------------------------------------------");
						goto IL_00b5;
						IL_00b5:
						num = 18;
						FileSystem.PrintLine(num5, " ERROR LOG  created at " + text);
						goto IL_00d8;
						IL_00d8:
						num = 19;
						FileSystem.PrintLine(num5, "---------------------------------------------------------");
						goto IL_00f5;
						IL_00f5:
						num = 20;
						FileSystem.PrintLine(num5);
						goto IL_0105;
						end_IL_0000_2:
						break;
					}
					num = 23;
					FileSystem.FileClose(num5);
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 518;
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

		public static void GetMessageText(string aRawText, ref string aText, ref string aTitle, string[] aArgArray = null)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			short num5 = default(short);
			short num6 = default(short);
			string[] array = default(string[]);
			int num7 = default(int);
			string replacement = default(string);
			string find = default(string);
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
							aText = string.Empty;
							goto IL_000a;
						case 335:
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
										goto IL_0023;
									case 5:
										goto IL_002e;
									case 6:
										goto IL_0033;
									case 7:
										goto IL_0044;
									case 8:
										goto IL_004c;
									case 9:
										goto IL_0065;
									case 10:
										goto IL_007c;
									case 11:
									case 12:
										goto IL_0088;
									case 13:
										goto IL_009a;
									case 14:
										goto IL_00a2;
									case 15:
										goto IL_00b1;
									case 16:
									case 17:
										goto end_IL_0000_2;
									case 20:
										num = 20;
										ProjectData.ClearProjectError();
										if (num2 != 0)
										{
											continue;
										}
										throw ProjectData.CreateProjectError(-2146828268);
									default:
										goto end_IL_0000;
									case 18:
									case 19:
									case 21:
										goto end_IL_0000_3;
									}
									break;
								}
								goto default;
							}
							IL_00a2:
							num = 14;
							aTitle = Strings.Left(aRawText, num5 - 1);
							goto IL_00b1;
							IL_000a:
							num = 2;
							aTitle = DEFAULT_MSGBOX_TITLE;
							goto IL_0014;
							IL_0014:
							num = 3;
							if (Strings.Len(aRawText) <= 0)
							{
								goto end_IL_0000_3;
							}
							goto IL_0023;
							IL_0023:
							num = 4;
							if (!Information.IsNothing(aArgArray))
							{
								goto IL_002e;
							}
							goto IL_0088;
							IL_002e:
							num = 5;
							num6 = 0;
							goto IL_0033;
							IL_0033:
							num = 6;
							array = aArgArray;
							num7 = 0;
							goto IL_0080;
							IL_0080:
							if (num7 < array.Length)
							{
								replacement = array[num7];
								goto IL_0044;
							}
							goto IL_0088;
							IL_00b1:
							num = 15;
							aRawText = Strings.Mid(aRawText, num5 + 1);
							break;
							IL_0044:
							num = 7;
							num6 = (short)(num6 + 1);
							goto IL_004c;
							IL_004c:
							num = 8;
							find = "%" + Conversions.ToString(unchecked((int)num6)) + "!";
							goto IL_0065;
							IL_0065:
							num = 9;
							aRawText = Strings.Replace(aRawText, find, replacement);
							num7++;
							goto IL_007c;
							IL_007c:
							num = 10;
							goto IL_0080;
							IL_0088:
							num = 12;
							num5 = (short)Strings.InStr(aRawText, "|");
							goto IL_009a;
							IL_009a:
							num = 13;
							if (num5 <= 1)
							{
								break;
							}
							goto IL_00a2;
							end_IL_0000_2:
							break;
						}
						num = 17;
						aText = aRawText;
						break;
					}
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 335;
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

		public static void ErrorHandler(string err_txt)
		{
			string text = "Error occured in the " + err_txt + " routine, caused by:\r\n" + Information.Err().Description + " (" + Conversions.ToString(Information.Err().Number) + ")\r\n";
			text += "\r\nPlease contact your Sulzer representative.";
			Interaction.MsgBox(text, MsgBoxStyle.OkOnly, "Error");
		}
	}
}
