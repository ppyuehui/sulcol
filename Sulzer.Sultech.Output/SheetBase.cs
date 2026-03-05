using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.PowerPacks.Printing.Compatibility.VB6;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.My;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Output
{
	public class SheetBase
	{
		private RichTextBox mRTB;

		private PictureBox mLogo;

		private string mName;

		private int mLineWidth;

		private int mLastLineNumber;

		protected double mCurrentYPosition;

		protected int LineWidth
		{
			get
			{
				return mLineWidth;
			}
			set
			{
				mLineWidth = value;
			}
		}

		public virtual string Name
		{
			get
			{
				return mName;
			}
			set
			{
				mName = value;
			}
		}

		protected RichTextBox Box
		{
			get
			{
				return mRTB;
			}
			set
			{
				mRTB = value;
			}
		}

		protected PictureBox Logo
		{
			get
			{
				return mLogo;
			}
			set
			{
				mLogo = value;
			}
		}

		protected bool IsCustomerPrintout => Operators.CompareString(mdlSulcolGlobals.Properties.get_Prop("PrintPreviewShowType").Value, Conversions.ToString(0), TextCompare: false) == 0;

		protected bool IsInternalPrintout => Operators.CompareString(mdlSulcolGlobals.Properties.get_Prop("PrintPreviewShowType").Value, Conversions.ToString(3), TextCompare: false) == 0;

		public virtual void DoRender(RichTextBox aRichTextBox, PictureBox aLogo, int aLineWidth, short aPageNr = 1, short aTotalPages = 1)
		{
			Box = aRichTextBox;
			mLogo = aLogo;
			mLineWidth = aLineWidth;
			mLastLineNumber = mRTB.GetLineFromCharIndex(Strings.Len(mRTB.Text));
			if (mLastLineNumber == 0)
			{
				mLastLineNumber = -1;
			}
			mCurrentYPosition = 0.0;
		}

		public void Clear(RichTextBox aRichTextBox)
		{
			if (mRTB == null)
			{
				mRTB = aRichTextBox;
			}
			mRTB.Text = string.Empty;
			mRTB.SelectionStart = 0;
		}

		protected void RenderFooter(short pagenr, short totalpages, short aOffset = 0, short aFooterAtLine = 0)
		{
			Printer printer = new Printer();
			double num = printer.PaperSize switch
			{
				1 => 855.0, 
				9 => 930.0, 
				65 => 950.0, 
				_ => 930.0, 
			};
			while (mCurrentYPosition < num)
			{
				AppendCarriageReturnLinefeed();
			}
			mRTB.SelectionTabs = new int[2] { 280, 533 };
			mRTB.SelectionFont = mdlSupport.ChangeFontsize(mRTB.SelectionFont, 8f);
			AppendToOutput("Design Notes: " + mdlSulcolGlobals.gProject.Info.Notes + "\r\n");
			AppendToOutput("Engineer Name: " + mdlSulcolGlobals.gProject.Info.EngineerName);
			if (Operators.CompareString(mdlSulcolGlobals.gProject.FileName, null, TextCompare: false) != 0 && mdlSulcolGlobals.gProject.FileName.Length > 40)
			{
				AppendToOutput("\tFile: " + Strings.Left(mdlSulcolGlobals.gProject.FileName, 19) + "...." + Strings.Right(mdlSulcolGlobals.gProject.FileName, 19));
			}
			else
			{
				AppendToOutput("\tFile: " + mdlSulcolGlobals.gProject.FileName);
			}
			if (Strings.Len(mdlSulcolGlobals.Properties.get_Prop("Department").Value) != 0)
			{
				AppendToOutput(", " + mdlSulcolGlobals.Properties.get_Prop("Department").Value);
			}
			if (Strings.Len(mdlSulcolGlobals.Properties.get_Prop("Location").Value) != 0)
			{
				AppendToOutput(", " + mdlSulcolGlobals.Properties.get_Prop("Location").Value);
			}
			AppendCarriageReturnLinefeed();
			mRTB.SelectionFont = mdlSupport.ChangeFontsize(mRTB.SelectionFont, 8f);
			mRTB.SelectionFont = mdlSupport.ChangeFontstyleItalic(mRTB.SelectionFont, aSetItalic: true);
			AppendToOutput("Copyright © " + Conversions.ToString(DateAndTime.Year(DateAndTime.Now)) + ". This information is the exclusive property of Sulzer Chemtech and it can not be distributed to any party without written \r\n");
			mRTB.SelectionFont = mdlSupport.ChangeFontstyleItalic(mRTB.SelectionFont, aSetItalic: true);
			AppendToOutput("consent from Sulzer Chemtech. The figures indicated herein are for information purposes only and not binding to the supplier. Any\r\n");
			mRTB.SelectionFont = mdlSupport.ChangeFontstyleItalic(mRTB.SelectionFont, aSetItalic: true);
			AppendToOutput("assured quality performance guarantee or specification may only be accepted, if expressly identified as such.");
			mRTB.SelectionFont = mdlSupport.ChangeFontsize(mRTB.SelectionFont, 8f);
			mRTB.SelectionFont = mdlSupport.ChangeFontstyleItalic(mRTB.SelectionFont, aSetItalic: false);
			AppendToOutput("\tPage " + Conversions.ToString((int)pagenr) + " of " + Conversions.ToString((int)totalpages));
		}

		protected void AppendCarriageReturnLinefeed()
		{
			mCurrentYPosition += mRTB.SelectionFont.GetHeight();
			mRTB.AppendText("\r\n");
		}

		protected void AppendToOutput(string aText)
		{
			if (aText.Contains("\r"))
			{
				string[] array = aText.Split('\r');
				mCurrentYPosition += (float)checked(array.Length - 1) * mRTB.SelectionFont.GetHeight();
			}
			mRTB.AppendText(aText);
		}

		protected void RenderHeader()
		{
			bool readOnly = mRTB.ReadOnly;
			mRTB.ReadOnly = false;
			mRTB.SelectionFont = mdlSupport.ChangeFontsize(mRTB.SelectionFont, 10f);
			mRTB.SelectionTabs = new int[4] { 2, 100, 267, 467 };
			AppendToOutput("\t\t\t" + mdlGLOBAL.APPLICATION_TITLE + " " + mdlGLOBAL.APPLICATION_VERSION + "\t");
			InsertPictureInRichTextBox(mRTB, mLogo.Image);
			AppendCarriageReturnLinefeed();
			CProjektInfo info = mdlSulcolGlobals.gProject.Info;
			mRTB.SelectionFont = mdlSupport.ChangeFontsize(mRTB.SelectionFont, 9f);
			AppendToOutput("Reference:\t" + info.Reference);
			mRTB.SelectionFont = mdlSupport.ChangeFontsize(mRTB.SelectionFont, 10f);
			AppendToOutput("\t\tSulzer Chemtech\r\n");
			mRTB.SelectionFont = mdlSupport.ChangeFontsize(mRTB.SelectionFont, 9f);
			AppendToOutput("Company:\t" + info.Customer + "\r\n");
			AppendToOutput("Service:\t" + info.ServiceName + "\r\n");
			AppendToOutput("Item:\t" + info.Item + "\r\n");
			AppendToOutput("Date Run:\t" + info.DateModified + "\r\n");
			info = null;
			mRTB.ReadOnly = readOnly;
		}

		protected virtual void InsertPictureInRichTextBox(RichTextBox RTB, Image Picture)
		{
			int try0000_dispatch = -1;
			int num = default(int);
			int num2 = default(int);
			int num3 = default(int);
			bool readOnly = default(bool);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						num = 1;
						MyProject.Computer.Clipboard.Clear();
						goto IL_0012;
					case 261:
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
									goto IL_0012;
								case 3:
									goto IL_0025;
								case 4:
									goto IL_002f;
								case 5:
									goto IL_0039;
								case 6:
									goto IL_0042;
								case 7:
									goto end_IL_0000_2;
								case 9:
									num = 9;
									Interaction.MsgBox("Error " + Conversions.ToString(Information.Err().Number) + ": " + Information.Err().Description, MsgBoxStyle.Critical, "InsertPictureInRichTextBox");
									goto case 10;
								case 10:
									num = 10;
									ProjectData.ClearProjectError();
									if (num2 != 0)
									{
										continue;
									}
									throw ProjectData.CreateProjectError(-2146828268);
								default:
									goto end_IL_0000;
								case 8:
								case 11:
									goto end_IL_0000_3;
								}
								break;
							}
							goto default;
						}
						IL_0042:
						num = 6;
						RTB.ReadOnly = readOnly;
						break;
						IL_0012:
						num = 2;
						MyProject.Computer.Clipboard.SetImage(Picture);
						goto IL_0025;
						IL_0025:
						num = 3;
						readOnly = RTB.ReadOnly;
						goto IL_002f;
						IL_002f:
						num = 4;
						RTB.ReadOnly = false;
						goto IL_0039;
						IL_0039:
						num = 5;
						RTB.Paste();
						goto IL_0042;
						end_IL_0000_2:
						break;
					}
					num = 7;
					double num5 = mCurrentYPosition;
					GraphicsUnit pageUnit = GraphicsUnit.Point;
					mCurrentYPosition = num5 + (double)Picture.GetBounds(ref pageUnit).Height;
					break;
					end_IL_0000:;
				}
				catch (object obj) when (obj is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj);
					try0000_dispatch = 261;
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

		protected virtual void RenderTitle(CSection aSection)
		{
			AppendThickLine();
			mRTB.SelectionFont = mdlSupport.ChangeFontsize(mRTB.SelectionFont, 10f);
			mRTB.SelectionFont = mdlSupport.ChangeFontstyleBold(mRTB.SelectionFont, aSetBold: true);
			mRTB.SelectionTabs = new int[2] { 100, 367 };
			switch (aSection.SectionType)
			{
			case CSection.eSectionType.stPacking:
			{
				CPackingGeometry cPackingGeometry = (CPackingGeometry)aSection.GeometryData;
				AppendToOutput("PACKING DESIGN Section " + Conversions.ToString((int)mdlSulcolGlobals.GetPrintoutSectionNumber(aSection)) + " " + aSection.sectionRemark.ValueAsString);
				AppendToOutput("\tGeometry: " + cPackingGeometry.GeometryName + "\r\n");
				break;
			}
			case CSection.eSectionType.stTRAY:
			{
				CTrayGeometry cTrayGeometry = (CTrayGeometry)aSection.GeometryData;
				AppendToOutput("TRAY DESIGN Section " + Conversions.ToString((int)mdlSulcolGlobals.GetPrintoutSectionNumber(aSection)) + " " + aSection.sectionRemark.ValueAsString + "  " + aSection.TrayGeometryData.DowncomerDesign.ValueAsString);
				AppendToOutput(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("\tGeometry: " + cTrayGeometry.GeometryName, Interaction.IIf(Operators.CompareString(cTrayGeometry.DowncomerType.RawValue, "TRUNCATED", TextCompare: false) == 0, " VGPlus Tray", "")), "\r\n")));
				break;
			}
			}
			mRTB.SelectionFont = mdlSupport.ChangeFontstyleBold(mRTB.SelectionFont, aSetBold: false);
			AppendThickLine();
		}

		protected virtual void AppendDividerLine()
		{
			mRTB.SelectionFont = mdlSupport.ChangeFontsize(mRTB.SelectionFont, 10f);
			AppendToOutput(new string('-', mLineWidth) + "\r\n");
		}

		protected void AppendThickLine()
		{
			mRTB.SelectionFont = mdlSupport.ChangeFontsize(mRTB.SelectionFont, 10f);
			mRTB.SelectionFont = mdlSupport.ChangeFontstyleBold(mRTB.SelectionFont, aSetBold: true);
			AppendToOutput(new string('-', mLineWidth) + "\r\n");
			mRTB.SelectionFont = mdlSupport.ChangeFontstyleBold(mRTB.SelectionFont, aSetBold: false);
		}

		protected void AppendTitleLine(string aLabel)
		{
			float size = mRTB.SelectionFont.Size;
			mRTB.SelectionFont = mdlSupport.ChangeFontsize(mRTB.SelectionFont, 10f);
			AppendToOutput(aLabel + "\r\n");
			mRTB.SelectionFont = mdlSupport.ChangeFontsize(mRTB.SelectionFont, size);
		}

		protected void PrintValue(object aValue, RichTextBox aBox)
		{
			bool flag = false;
			if (aValue == null)
			{
				aValue = string.Empty;
			}
			if (aValue is CValue)
			{
				if (Conversions.ToDouble(mdlSulcolGlobals.Properties.get_Prop("PrintPreviewShowType").Value) == 3.0)
				{
					object left = NewLateBinding.LateGet(aValue, null, "State", new object[0], null, null, null);
					if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectEqual(left, ErrorState.esError, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, ErrorState.esWarning, TextCompare: false))) ? ((object)true) : ((object)false)))
					{
						flag = true;
					}
					else if (mdlSupport.IsReallyNumeric(Conversions.ToString(NewLateBinding.LateGet(aValue, null, "ValueAsString", new object[0], null, null, null))))
					{
						object instance = aValue;
						object[] array = new object[1];
						object instance2 = aValue;
						array[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance2, null, "ValueAsString", new object[0], null, null, null));
						object[] array2 = array;
						bool[] array3 = new bool[1] { true };
						object operand = NewLateBinding.LateGet(instance, null, "InRange", array2, null, null, array3);
						if (array3[0])
						{
							NewLateBinding.LateSetComplex(instance2, null, "ValueAsString", new object[1] { RuntimeHelpers.GetObjectValue(array2[0]) }, null, null, OptimisticSet: true, RValueBase: false);
						}
						if (Conversions.ToBoolean(Operators.NotObject(operand)))
						{
							flag = true;
						}
					}
					else
					{
						flag = true;
					}
					if (flag)
					{
						aBox.SelectionFont = mdlSupport.ChangeFontstyleBold(aBox.SelectionFont, aSetBold: true);
					}
				}
				AppendToOutput("\t" + Conversions.ToString(NewLateBinding.LateGet(aValue, null, "ValueAsString", new object[0], null, null, null)));
				aBox.SelectionFont = mdlSupport.ChangeFontstyleBold(aBox.SelectionFont, aSetBold: false);
				AppendToOutput(" ");
			}
			else
			{
				switch (Versioned.TypeName(RuntimeHelpers.GetObjectValue(aValue)))
				{
				case "Integer":
				case "Double":
				case "Short":
				case "Single":
					AppendToOutput("\t" + Conversions.ToString(aValue));
					break;
				case "String":
					PrintTagedString(Conversions.ToString(aValue), aBox);
					break;
				case "CBoolValue":
					AppendToOutput("\t" + Conversions.ToString(NewLateBinding.LateGet(aValue, null, "RawValue", new object[0], null, null, null)));
					break;
				default:
					AppendToOutput("\t" + Conversions.ToString(NewLateBinding.LateGet(aValue, null, "ValueAsString", new object[0], null, null, null)));
					break;
				}
			}
		}

		private void PrintTagedString(string aString, RichTextBox aBox)
		{
			AppendToOutput("\t");
			Font selectionFont = aBox.SelectionFont;
			short num = 1;
			short num2 = 1;
			checked
			{
				do
				{
					num = (short)Strings.InStr(num, aString, "<b>");
					if (num <= 0)
					{
						break;
					}
					short num3 = Conversions.ToShort(Interaction.IIf(num2 > 1, num2 + 4, num2));
					AppendSubstringSilent(aBox, aString, num3, (short)unchecked(num - num3));
					num2 = (short)Strings.InStr(num, aString, "</b>");
					num3 = (short)(num + 3);
					aBox.SelectionFont = mdlSupport.ChangeFontstyleBold(aBox.SelectionFont, aSetBold: true);
					AppendSubstringSilent(aBox, aString, (short)(num + 3), (short)unchecked(num2 - num3));
					aBox.SelectionFont = selectionFont;
					num = (short)(num2 + 3);
				}
				while (num < Strings.Len(aString));
				AppendSubstringSilent(aBox, aString, Conversions.ToShort(Interaction.IIf(num2 > 1, num2 + 4, num2)), -1);
			}
		}

		private void AppendSubstringSilent(RichTextBox aBox, string aString, short aStart, short aLength = -1)
		{
			string text = ((aLength >= 0) ? Strings.Mid(aString, aStart, aLength) : Strings.Mid(aString, aStart));
			if (text.Length > 0)
			{
				AppendToOutput(text);
			}
		}
	}
}
