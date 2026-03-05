using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Forms;

namespace Sulzer.Sultech.Test
{
	public class CApplicationTest
	{
		[DllImport("kernel32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		private static extern void Sleep(int dwMilliseconds);

		public void TestIt()
		{
			FormAccess.FormMain().test();
		}

		public List<string> ImportTest(string aDir, bool aWaitAfterSketch = false)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			List<string> list = default(List<string>);
			int num2 = default(int);
			int num3 = default(int);
			short num5 = default(short);
			string fileName = default(string);
			int num6 = default(int);
			string[] files = default(string[]);
			string text = default(string);
			short num7 = default(short);
			short num8 = default(short);
			MsgBoxResult msgBoxResult = default(MsgBoxResult);
			string text2 = default(string);
			short num9 = default(short);
			List<string> list2 = default(List<string>);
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
							list = new List<string>();
							goto IL_000a;
						case 919:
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
										goto IL_0024;
									case 4:
										goto IL_002f;
									case 5:
										goto IL_0046;
									case 6:
										goto IL_004f;
									case 9:
										goto IL_0096;
									case 10:
										goto IL_009a;
									case 11:
										goto IL_00af;
									case 12:
										goto IL_00b9;
									case 13:
										goto IL_00c7;
									case 14:
										goto IL_00db;
									case 15:
										goto IL_00ef;
									case 16:
										goto IL_00f9;
									case 17:
										goto IL_011b;
									case 18:
										goto IL_0130;
									case 19:
										goto IL_013a;
									case 20:
										goto IL_014b;
									case 21:
										goto IL_0155;
									case 22:
										goto IL_0163;
									case 23:
										goto IL_0171;
									case 24:
										goto IL_0178;
									case 25:
										goto IL_0190;
									case 26:
										goto IL_0198;
									case 27:
										goto IL_01a1;
									case 29:
										goto IL_01ba;
									case 30:
										goto IL_01c2;
									case 32:
										goto IL_01db;
									case 36:
										goto IL_01e3;
									case 37:
										goto IL_01e7;
									case 28:
									case 31:
									case 34:
									case 35:
									case 38:
									case 39:
										goto IL_01f1;
									case 7:
									case 8:
									case 40:
									case 41:
										goto IL_01fa;
									case 42:
										goto IL_0200;
									case 33:
									case 43:
										goto IL_020f;
									case 44:
										goto IL_0230;
									case 45:
										goto IL_023d;
									case 46:
										goto end_IL_0000_2;
									case 47:
										num = 47;
										num5 = (short)(num5 + 1);
										goto case 48;
									case 48:
										num = 48;
										if (!string.IsNullOrEmpty(fileName))
										{
											goto case 49;
										}
										goto case 50;
									case 49:
										num = 49;
										Interaction.MsgBox("Error in File: " + fileName + "\r\n" + Information.Err().Description);
										goto case 50;
									case 50:
									case 51:
										num = 51;
										ProjectData.ClearProjectError();
										if (num2 != 0)
										{
											continue;
										}
										throw ProjectData.CreateProjectError(-2146828268);
									default:
										goto end_IL_0000;
									case 52:
										goto end_IL_0000_3;
									}
									break;
								}
								goto default;
							}
							IL_01fa:
							num6++;
							goto IL_0200;
							IL_000a:
							num = 2;
							files = Directory.GetFiles(aDir);
							num6 = 0;
							goto IL_0204;
							IL_0204:
							if (num6 < files.Length)
							{
								text = files[num6];
								goto IL_0024;
							}
							goto IL_020f;
							IL_0200:
							num = 42;
							goto IL_0204;
							IL_0024:
							num = 3;
							fileName = Path.GetFileName(text);
							goto IL_002f;
							IL_002f:
							num = 4;
							if (Operators.CompareString(Path.GetExtension(fileName), ".pdf", TextCompare: false) == 0)
							{
								goto IL_0046;
							}
							goto IL_0096;
							IL_0046:
							num = 5;
							if (aWaitAfterSketch)
							{
								goto IL_004f;
							}
							goto IL_01fa;
							IL_004f:
							num = 6;
							Process.Start("\"" + Path.GetFullPath(aDir) + "\\" + fileName + "\"");
							goto IL_01fa;
							IL_0096:
							num = 9;
							goto IL_009a;
							IL_009a:
							num = 10;
							if (FormAccess.FormMain().DoOpenFromMRU(text))
							{
								goto IL_00af;
							}
							goto IL_01fa;
							IL_00af:
							num = 11;
							WaitABit();
							goto IL_00b9;
							IL_00b9:
							num = 12;
							FormAccess.FormExportRTF().ShowLast();
							goto IL_00c7;
							IL_00c7:
							num = 13;
							FormAccess.FormExportRTF().optSectionsIntern.Checked = true;
							goto IL_00db;
							IL_00db:
							num = 14;
							FormAccess.FormExportRTF().chkPrintInternals.CheckState = CheckState.Checked;
							goto IL_00ef;
							IL_00ef:
							num = 15;
							WaitABit();
							goto IL_00f9;
							IL_00f9:
							num = 16;
							num7 = (short)(FormAccess.FormExportRTF().cboCollection.Items.Count - 1);
							num8 = 0;
							goto IL_0145;
							IL_0145:
							if (num8 <= num7)
							{
								goto IL_011b;
							}
							goto IL_014b;
							IL_014b:
							num = 20;
							WaitABit();
							goto IL_0155;
							IL_0155:
							num = 21;
							FormAccess.FormExportRTF().Hide();
							goto IL_0163;
							IL_0163:
							num = 22;
							FormAccess.FormSketch().Show();
							goto IL_0171;
							IL_0171:
							num = 23;
							if (aWaitAfterSketch)
							{
								goto IL_0178;
							}
							goto IL_01e3;
							IL_0178:
							num = 24;
							msgBoxResult = Interaction.MsgBox(text + "\r\nOK?", MsgBoxStyle.YesNoCancel);
							goto IL_0190;
							IL_0190:
							num = 25;
							if (msgBoxResult == MsgBoxResult.No)
							{
								goto IL_0198;
							}
							goto IL_01ba;
							IL_0198:
							num = 26;
							num5 = (short)(num5 + 1);
							goto IL_01a1;
							IL_01a1:
							num = 27;
							list.Add(text + "...failed");
							goto IL_01f1;
							IL_01ba:
							num = 29;
							if (msgBoxResult == MsgBoxResult.Yes)
							{
								goto IL_01c2;
							}
							goto IL_01db;
							IL_01c2:
							num = 30;
							list.Add(text + "...ok");
							goto IL_01f1;
							IL_01db:
							num = 32;
							goto IL_020f;
							IL_020f:
							num = 43;
							text2 = unchecked("Test Result: \r\nChecked: " + Conversions.ToString((int)num9) + "\r\nErrors: " + Conversions.ToString((int)num5));
							goto IL_0230;
							IL_0230:
							num = 44;
							list.Add(text2);
							goto IL_023d;
							IL_023d:
							num = 45;
							Interaction.MsgBox(text2, MsgBoxStyle.Information, "Test Finished.");
							break;
							IL_01e3:
							num = 36;
							goto IL_01e7;
							IL_01e7:
							num = 37;
							LongWait();
							goto IL_01f1;
							IL_01f1:
							num = 39;
							num9 = (short)(num9 + 1);
							goto IL_01fa;
							IL_011b:
							num = 17;
							FormAccess.FormExportRTF().cboCollection.SelectedIndex = num8;
							goto IL_0130;
							IL_0130:
							num = 18;
							WaitABit();
							goto IL_013a;
							IL_013a:
							num = 19;
							num8 = (short)unchecked(num8 + 1);
							goto IL_0145;
							end_IL_0000_2:
							break;
						}
						num = 46;
						list2 = list;
						break;
					}
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 919;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_3:
				break;
			}
			List<string> result = list2;
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		private void WaitABit()
		{
			short num = 0;
			checked
			{
				do
				{
					Application.DoEvents();
					Sleep(50);
					num = (short)unchecked(num + 1);
				}
				while (num <= 10);
			}
		}

		private void LongWait()
		{
			short num = 0;
			checked
			{
				do
				{
					Application.DoEvents();
					Sleep(500);
					num = (short)unchecked(num + 1);
				}
				while (num <= 10);
			}
		}
	}
}
