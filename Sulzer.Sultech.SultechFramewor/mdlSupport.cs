using System;
using System.Collections;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility.VB6;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.PowerPacks.Printing.Compatibility.VB6;

namespace Sulzer.Sultech.SultechFramework
{
	[StandardModule]
	internal sealed class mdlSupport
	{
		public class FileLogger : LoggerBase
		{
			private readonly string mLogfilePath;

			private DateTime mLastTimestamp;

			private bool mLogIntervals;

			private bool mAutoflush;

			private StringBuilder mBuilder;

			public FileLogger(int aLogLevel, string aLogfilePath, bool aAutoFlush, bool aLogIntervals)
				: base(aLogLevel)
			{
				mLogfilePath = aLogfilePath;
				mAutoflush = aAutoFlush;
				mLastTimestamp = DateTime.Now;
				mLogIntervals = aLogIntervals;
				mBuilder = new StringBuilder();
				if (string.IsNullOrEmpty(mLogfilePath))
				{
					throw new ArgumentException("aLogfilePath");
				}
				if (File.Exists(mLogfilePath))
				{
					File.Delete(mLogfilePath);
				}
			}

			protected override void WriteMessage(string aMessage)
			{
				string text = string.Empty;
				if (mLogIntervals)
				{
					DateTime now = DateTime.Now;
					text = Conversions.ToString((now - mLastTimestamp).TotalMilliseconds) + " ms\n";
					mLastTimestamp = now;
				}
				if (mAutoflush)
				{
					File.AppendAllText(mLogfilePath, text + aMessage + "\n");
				}
				else
				{
					mBuilder.AppendLine(text + aMessage);
				}
			}

			public void Flush()
			{
				if (mBuilder != null && mBuilder.Length != 0 && !mAutoflush)
				{
					File.AppendAllText(mLogfilePath, mBuilder.ToString());
					mBuilder.Remove(0, mBuilder.Length);
				}
			}

			protected override void Finalize()
			{
				Flush();
				base.Finalize();
			}
		}

		public abstract class LoggerBase
		{
			private const string ERROR_MESSAGE_FORMAT = "[{0}]\t{1}:\t{2}";

			private const string DATE_FORMAT = "dd.MM.yyyy HH:mm:ss.ffff";

			protected int mLogLevel;

			protected LoggerBase(int aLogLevel)
			{
				mLogLevel = aLogLevel;
			}

			public void Debug(string aMessage)
			{
				if (mLogLevel >= 4)
				{
					WriteMessage(string.Format("[{0}]\t{1}:\t{2}", "D", DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss.ffff"), aMessage));
				}
			}

			public void Info(string aMessage)
			{
				if (mLogLevel >= 3)
				{
					WriteMessage(string.Format("[{0}]\t{1}:\t{2}", "I", DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss.ffff"), aMessage));
				}
			}

			public void Warning(string aMessage)
			{
				if (mLogLevel >= 2)
				{
					WriteMessage(string.Format("[{0}]\t{1}:\t{2}", "W", DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss.ffff"), aMessage));
				}
			}

			public void Error(string aMessage)
			{
				if (mLogLevel >= 1)
				{
					WriteMessage(string.Format("[{0}]\t{1}:\t{2}", "E", DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss.ffff"), aMessage));
				}
			}

			protected abstract void WriteMessage(string aMessage);
		}

		private const int CB_SETDROPPEDWIDTH = 352;

		private static FileLogger mLogger;

		private static bool mVerboseLog;

		private static bool mLogToOutputToo;

		public static bool ArePrinterInstalled()
		{
			return GlobalModule.Printers.Count > 0;
		}

		public static double TextWidth(string aString, Font aFont, Graphics aGraphics)
		{
			return aGraphics.MeasureString(aString, aFont).Width;
		}

		public static Font ChangeFontstyleBold(Font aFont, bool aSetBold)
		{
			FontStyle style = aFont.Style;
			style = ((!aSetBold) ? (style & ~FontStyle.Bold) : (style | FontStyle.Bold));
			return new Font(aFont, style);
		}

		public static Font ChangeFontstyleItalic(Font aFont, bool aSetItalic)
		{
			FontStyle style = aFont.Style;
			style = ((!aSetItalic) ? (style & ~FontStyle.Italic) : (style | FontStyle.Italic));
			return new Font(aFont, style);
		}

		public static Font ChangeFontsize(Font aFont, float aNewSize)
		{
			return new Font(aFont.FontFamily, aNewSize, aFont.Style, aFont.Unit, aFont.GdiCharSet, aFont.GdiVerticalFont);
		}

		public static bool IsFormLoaded(string aFormName)
		{
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = Application.OpenForms.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Form form = (Form)enumerator.Current;
					if (Operators.CompareString(form.Name, aFormName, TextCompare: false) == 0)
					{
						return true;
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
			return false;
		}

		public static short FilterKeys(ref short aKeyAscii, short aTyp, TextBox aTb = null)
		{
			string text = Conversions.ToString(Strings.UCase(Strings.ChrW(aKeyAscii)));
			checked
			{
				switch (aTyp)
				{
				case 3:
				case 4:
				{
					string text3 = text;
					if (Operators.CompareString(text3, "A", TextCompare: false) < 0 || Operators.CompareString(text3, "Z", TextCompare: false) > 0)
					{
						switch (text3)
						{
						case "-":
						case "_":
						case "'":
						case "É":
						case "À":
						case "È":
						case "Ä":
						case "Ö":
						case "Ü":
						case "\b":
						case ".":
							break;
						default:
							goto IL_013b;
						}
					}
					if (aTyp == 4)
					{
						aKeyAscii = (short)Strings.AscW(text);
					}
					break;
				}
				case 1:
				case 2:
				{
					string text2 = text;
					if ((Operators.CompareString(text2, "0", TextCompare: false) < 0 || Operators.CompareString(text2, "9", TextCompare: false) > 0) && (Operators.CompareString(text2, "A", TextCompare: false) < 0 || Operators.CompareString(text2, "Z", TextCompare: false) > 0))
					{
						switch (text2)
						{
						case "-":
						case "_":
						case "'":
						case "É":
						case "À":
						case "È":
						case "Ä":
						case "Ö":
						case "Ü":
						case "\b":
						case ".":
							break;
						default:
							goto IL_0272;
						}
					}
					if (aTyp == 2)
					{
						aKeyAscii = (short)Strings.AscW(text);
					}
					break;
				}
				case 5:
					switch (aKeyAscii)
					{
					default:
						aKeyAscii = 0;
						break;
					case 8:
					case 12:
					case 48:
					case 49:
					case 50:
					case 51:
					case 52:
					case 53:
					case 54:
					case 55:
					case 56:
					case 57:
					case 110:
						break;
					}
					break;
				case 6:
				{
					string left3 = text;
					if ((Operators.CompareString(left3, "0", TextCompare: false) < 0 || Operators.CompareString(left3, "9", TextCompare: false) > 0) && Operators.CompareString(left3, "E", TextCompare: false) != 0 && Operators.CompareString(left3, "-", TextCompare: false) != 0 && Operators.CompareString(left3, "$", TextCompare: false) != 0 && Operators.CompareString(left3, "#", TextCompare: false) != 0 && Operators.CompareString(left3, "\b", TextCompare: false) != 0 && Operators.CompareString(left3, "\u0010", TextCompare: false) != 0 && Operators.CompareString(left3, "%", TextCompare: false) != 0 && Operators.CompareString(left3, ",", TextCompare: false) != 0 && Operators.CompareString(left3, "'", TextCompare: false) != 0 && Operators.CompareString(left3, ".", TextCompare: false) != 0 && Operators.CompareString(left3, ".", TextCompare: false) != 0)
					{
						aKeyAscii = 0;
					}
					if (aTb != null && ((aKeyAscii == 46) | (aKeyAscii == 44)) && (((Strings.InStr(aTb.Text, ".") > 0) | (Strings.InStr(aTb.Text, ",") > 0)) & (aTb.SelectionLength != Strings.Len(aTb.Text))))
					{
						aKeyAscii = 0;
						short result = default(short);
						return result;
					}
					break;
				}
				case 7:
				{
					string left2 = text;
					if ((Operators.CompareString(left2, "0", TextCompare: false) < 0 || Operators.CompareString(left2, "9", TextCompare: false) > 0) && Operators.CompareString(left2, "\b", TextCompare: false) != 0 && Operators.CompareString(left2, ".", TextCompare: false) != 0 && Operators.CompareString(left2, ".", TextCompare: false) != 0)
					{
						aKeyAscii = 0;
					}
					break;
				}
				case 8:
					{
						string left = text;
						if ((Operators.CompareString(left, "0", TextCompare: false) < 0 || Operators.CompareString(left, "9", TextCompare: false) > 0) && Operators.CompareString(left, "\b", TextCompare: false) != 0 && Operators.CompareString(left, ",", TextCompare: false) != 0 && Operators.CompareString(left, "'", TextCompare: false) != 0 && Operators.CompareString(left, ".", TextCompare: false) != 0 && Operators.CompareString(left, "-", TextCompare: false) != 0 && Operators.CompareString(left, ".", TextCompare: false) != 0)
						{
							aKeyAscii = 0;
						}
						break;
					}
					IL_013b:
					aKeyAscii = 0;
					break;
					IL_0272:
					aKeyAscii = 0;
					break;
				}
				return aKeyAscii;
			}
		}

		public static void MarkAndFocus(Control aControl, bool aFocus = true)
		{
			if (aControl is TextBox)
			{
				TextBox textBox = (TextBox)aControl;
				textBox.SelectionStart = 0;
				textBox.SelectionLength = Strings.Len(textBox.Text);
				textBox = null;
			}
			else if (aControl is ComboBox)
			{
				ComboBox comboBox = (ComboBox)aControl;
				comboBox.SelectionStart = 0;
				comboBox.SelectionLength = Strings.Len(comboBox.Text);
				comboBox = null;
			}
			if (aFocus)
			{
				aControl.Focus();
			}
		}

		public static string LocalizeStringValue(string aValue)
		{
			string result = "0";
			if (IsReallyNumeric(aValue))
			{
				string left = Strings.Mid(Strings.Format(1.1, "0.0"), 2, 1);
				if (Operators.CompareString(left, ".", TextCompare: false) == 0)
				{
					result = Strings.Replace(aValue, ",", ".");
				}
				else if (Operators.CompareString(left, ",", TextCompare: false) == 0)
				{
					result = Strings.Replace(aValue, ".", ",");
				}
			}
			return result;
		}

		public static double LocalizedStringValueToDouble(string aValue)
		{
			aValue = LocalizeStringValue(aValue);
			if (!double.TryParse(aValue, out var result))
			{
				return 0.0;
			}
			return result;
		}

		public static bool IsReallyNumeric(string aValue)
		{
			if (string.IsNullOrEmpty(aValue))
			{
				return false;
			}
			return Versioned.IsNumeric(aValue);
		}

		public static double CNum(string numStr)
		{
			if (!double.TryParse(numStr, out var result))
			{
				return 0.0;
			}
			return result;
		}

		public static void AdjustComboWidth(Form aForm, ComboBox aComboBox)
		{
			float num = 0f;
			checked
			{
				short num2 = (short)aComboBox.Items.Count;
				for (short num3 = 0; num3 <= num2; num3 = (short)unchecked(num3 + 1))
				{
					double b = TextWidth(Support.GetItemString(aComboBox, num3), aForm.Font, aForm.CreateGraphics());
					num = (float)Max(num, b);
				}
			}
		}

		public static short GetListIndex(string aListEntry, ComboBox aList)
		{
			checked
			{
				short num = (short)aList.Items.Count;
				for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					if (Operators.ConditionalCompareObjectEqual(aList.Items[num2], aListEntry, TextCompare: false))
					{
						return num2;
					}
				}
				short result = default(short);
				return result;
			}
		}

		public static double Min(double a, double B)
		{
			if (B < a)
			{
				return B;
			}
			return a;
		}

		public static double Max(double a, double B)
		{
			if (B > a)
			{
				return B;
			}
			return a;
		}

		public static short GetArrayIndex(string aString, string[] aArray)
		{
			checked
			{
				short num = (short)Information.UBound(aArray);
				for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					if (Operators.CompareString(aArray[num2], aString, TextCompare: false) == 0)
					{
						return num2;
					}
				}
				return -1;
			}
		}

		public static bool IsComponentInstalled(string aComponentName)
		{
			bool result = true;
			try
			{
				object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject(aComponentName));
				NewLateBinding.LateCall(objectValue, null, "quit", new object[0], null, null, null, IgnoreReturn: true);
				return result;
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				Interaction.MsgBox("The required component [" + aComponentName + "] was not found on your system.\r\nPlease install the component to use this function.", MsgBoxStyle.Information, "Required component not found");
				result = false;
				ProjectData.ClearProjectError();
				return result;
			}
			finally
			{
				object objectValue = null;
			}
		}

		[Conditional("DEBUG")]
		public static void DebugCreateLogger()
		{
			mLogger = new FileLogger(4, Application.StartupPath + "\\DebugLog.log", aAutoFlush: true, aLogIntervals: true);
			mVerboseLog = false;
			mLogToOutputToo = true;
		}

		[Conditional("DEBUG")]
		public static void DebugLog(string aText, bool aVerbose = false)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StackTrace stackTrace = new StackTrace(fNeedFileInfo: true);
			StackFrame frame = stackTrace.GetFrame(1);
			string name = frame.GetMethod().Name;
			stringBuilder.AppendLine();
			if (mVerboseLog || aVerbose)
			{
				if (stackTrace.FrameCount > 2)
				{
					stringBuilder.AppendFormat("{0}{1} {2}", " |        ", "Called by:", stackTrace.GetFrame(2).ToString());
				}
				stringBuilder.AppendFormat("{0}{1} {2}", " |        ", "Location: ", frame.ToString());
			}
			stringBuilder.AppendFormat("{0}{1} {2}", " |        ", "Message:  ", aText);
			stringBuilder.AppendLine();
			if (mLogger != null)
			{
				mLogger.Debug(stringBuilder.ToString());
			}
			if (!mLogToOutputToo)
			{
				_ = mLogger;
			}
		}

		[Conditional("DEBUG")]
		public static void DebugLogMethod(string aText = "", bool aVerbose = false)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StackTrace stackTrace = new StackTrace(fNeedFileInfo: true);
			StackFrame frame = stackTrace.GetFrame(1);
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(frame.GetFileName());
			string name = frame.GetMethod().Name;
			stringBuilder.AppendLine();
			if (mVerboseLog || aVerbose)
			{
				if (stackTrace.FrameCount > 2)
				{
					stringBuilder.AppendFormat("{0}{1} {2}", " |= = = = ", "Called by:", stackTrace.GetFrame(2).ToString());
				}
				stringBuilder.AppendFormat("{0}{1} {2}", " |= = = = ", "Location of Call: ", frame.ToString());
			}
			stringBuilder.AppendFormat("{0}{1} {2}", " |= = = = ", "Method: ", fileNameWithoutExtension + "." + name);
			if (!string.IsNullOrEmpty(aText))
			{
				stringBuilder.AppendLine();
				stringBuilder.AppendFormat("{0}{1} {2}", " |= = = = ", "Message:  ", aText);
			}
			stringBuilder.AppendLine();
			mLogger.Debug(stringBuilder.ToString());
			_ = mLogToOutputToo;
		}

		[Conditional("DEBUG")]
		public static void DebugFlush()
		{
			mLogger.Flush();
		}
	}
}
