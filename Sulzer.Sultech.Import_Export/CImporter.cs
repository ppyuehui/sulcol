using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Forms;
using Sulzer.Sultech.Graph;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Import_Export
{
	public class CImporter
	{
		private struct record
		{
			[VBFixedString(10)]
			public string TableName;

			[VBFixedString(5)]
			public string SectionNumber;

			[VBFixedString(25)]
			public string fieldName;

			[VBFixedString(50)]
			public string fieldValue;

			public static int Length => 90;
		}

		private struct sectionDataMapping
		{
			public short FluidIndex;

			public string FluidName;

			public short GeometryIndex;

			public double GasFlowMultiplier;

			public double LiquidFlowMultiplier;
		}

		private const short tabletop = 2;

		private const short tableleft = 1;

		public bool ImportExcelFile(string aFileName)
		{
			int try0000_dispatch = -1;
			int num3 = default(int);
			int num2 = default(int);
			int num = default(int);
			object obj = default(object);
			bool flag = default(bool);
			short num6 = default(short);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					int num4;
					short num5;
					switch (try0000_dispatch)
					{
					default:
						ProjectData.ClearProjectError();
						num3 = 2;
						goto IL_0008;
					case 3833:
						{
							num2 = num;
							switch (num3)
							{
							case 2:
								break;
							case 1:
								goto IL_0eb3;
							default:
								goto end_IL_0000;
							}
							goto IL_0d67;
						}
						IL_0d67:
						num = 10;
						using (new ExcelUICultureChanger())
						{
							switch (Information.Err().Number)
							{
							case 13:
								ProjectData.ClearProjectError();
								if (num2 == 0)
								{
									throw ProjectData.CreateProjectError(-2146828268);
								}
								goto end_IL_0d72;
							case 429:
								Interaction.MsgBox("Error establishing OLE Link to Excel. Please check if Excel is properly installed.");
								Cursor.Current = Cursors.Default;
								NewLateBinding.LateCall(obj, null, "quit", new object[0], null, null, null, IgnoreReturn: true);
								obj = null;
								break;
							case -2147483640:
								Interaction.MsgBox("A grave error occurred when importing an Excel file. Please make sure the file has the right format. Error" + Conversions.ToString(Information.Err().Number) + ". " + Information.Err().Description);
								Cursor.Current = Cursors.Default;
								NewLateBinding.LateCall(obj, null, "quit", new object[0], null, null, null, IgnoreReturn: true);
								obj = null;
								break;
							default:
								Interaction.MsgBox("An unexpected error occurred. Error " + Conversions.ToString(Information.Err().Number) + ". " + Information.Err().Description);
								Cursor.Current = Cursors.Default;
								NewLateBinding.LateCall(obj, null, "quit", new object[0], null, null, null, IgnoreReturn: true);
								obj = null;
								break;
							}
							goto end_IL_0000_2;
							end_IL_0d72:;
						}
						goto IL_0eb3;
						IL_0eb3:
						num4 = num2 + 1;
						num2 = 0;
						switch (num4)
						{
						case 1:
							break;
						case 2:
							goto IL_0008;
						case 3:
							goto IL_000e;
						case 4:
							goto IL_0014;
						case 5:
							goto IL_001a;
						case 6:
							goto IL_0027;
						case 7:
						case 8:
							goto end_IL_0000_3;
						case 10:
							goto IL_0d67;
						case 11:
						case 12:
							num = 12;
							Cursor.Current = Cursors.Default;
							goto end_IL_0000_2;
						default:
							goto end_IL_0000;
						case 9:
						case 13:
							goto end_IL_0000_2;
						}
						goto default;
						IL_0008:
						num = 2;
						flag = true;
						goto IL_000e;
						IL_000e:
						num = 3;
						num5 = 3;
						goto IL_0014;
						IL_0014:
						num = 4;
						num6 = 1;
						goto IL_001a;
						IL_001a:
						num = 5;
						Cursor.Current = Cursors.WaitCursor;
						goto IL_0027;
						IL_0027:
						num = 6;
						using (new ExcelUICultureChanger())
						{
							obj = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Excel.Application"));
							object instance = NewLateBinding.LateGet(obj, null, "Workbooks", new object[0], null, null, null);
							object[] array = new object[1] { aFileName };
							object[] arguments = array;
							bool[] array2 = new bool[1] { true };
							NewLateBinding.LateCall(instance, null, "Open", arguments, null, null, array2, IgnoreReturn: true);
							if (array2[0])
							{
								aFileName = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(string));
							}
							short num7 = 0;
							object obj2 = obj;
							string left;
							do
							{
								num7 = checked((short)(num7 + 1));
								object instance2 = obj2;
								object[] array3 = new object[2] { num7, num6 };
								object[] arguments2 = array3;
								array2 = new bool[2] { true, true };
								object instance3 = NewLateBinding.LateGet(instance2, null, "Cells", arguments2, null, null, array2);
								if (array2[0])
								{
									num7 = (short)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(short));
								}
								if (array2[1])
								{
									num6 = (short)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(short));
								}
								left = Conversions.ToString(NewLateBinding.LateGet(instance3, null, "Value", new object[0], null, null, null));
							}
							while (!(Operators.CompareString(left, "Bed", TextCompare: false) == 0 || num7 > 100));
							num5 = num7;
							num7 = 0;
							checked
							{
								do
								{
									object instance4 = obj2;
									object[] array3 = new object[2]
									{
										num5,
										num6 + 2 + num7 * 2
									};
									object[] arguments3 = array3;
									array2 = new bool[2] { true, false };
									object instance5 = NewLateBinding.LateGet(instance4, null, "Cells", arguments3, null, null, array2);
									if (array2[0])
									{
										num5 = (short)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(short));
									}
									left = Conversions.ToString(NewLateBinding.LateGet(instance5, null, "Value", new object[0], null, null, null));
									num7 = (short)(num7 + 1);
								}
								while (!unchecked(Strings.Len(left) == 0 || num7 == 22));
								short num8 = (short)(num7 - 1);
								if (unchecked(num5 > 100 || num8 > 20))
								{
									Interaction.MsgBox("Invalid Excel File.");
									Cursor.Current = Cursors.Default;
									goto end_IL_0000_2;
								}
								if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(obj2, null, "Cells", new object[2]
								{
									num5 + 1,
									num6 + 1
								}, null, null, null), null, "value", new object[0], null, null, null), "ft", TextCompare: false))
								{
									mdlSulcolGlobals.UnitTypeModel.unitType = mdlSulcolGlobals.UnitType.US;
								}
								else
								{
									mdlSulcolGlobals.UnitTypeModel.unitType = mdlSulcolGlobals.UnitType.SI;
								}
								short num9 = num8;
								for (num7 = 1; num7 <= num9; num7 = (short)unchecked(num7 + 1))
								{
									CSection cSection = new CSection();
									cSection.Init(CSection.eSectionType.stPacking);
									CPackingGeometry cPackingGeometry = (CPackingGeometry)cSection.GeometryData;
									cPackingGeometry.Diameter.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(obj2, null, "Cells", new object[2]
									{
										num5 + 1,
										num6 + num7 * 2
									}, null, null, null), null, "Value", new object[0], null, null, null)));
									double num10 = ((mdlSulcolGlobals.UnitTypeModel.unitType != mdlSulcolGlobals.UnitType.SI) ? 12.0 : 1000.0);
									cPackingGeometry.Diameter.SI = cPackingGeometry.Diameter.SI * num10;
									left = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(obj2, null, "Cells", new object[2]
									{
										num5 + 2,
										num6 + num7 * 2
									}, null, null, null), null, "Value", new object[0], null, null, null));
									string text = Strings.Trim(left);
									cPackingGeometry.PackingType.RawValue = text;
									cPackingGeometry.Thickness.SI = mdlPackingCalc.Packtxt2PackObject(text).Thickness[0];
									cPackingGeometry.MaterialType.RawValue = Strings.Trim(Strings.Mid(Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(obj2, null, "Cells", new object[2]
									{
										num5 + 3,
										num6 + num7 * 2
									}, null, null, null), null, "Value", new object[0], null, null, null)), 1, Strings.InStr(Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(obj2, null, "Cells", new object[2]
									{
										num5 + 3,
										num6 + num7 * 2
									}, null, null, null), null, "Value", new object[0], null, null, null)), "(") - 1));
									cPackingGeometry.NTSReq.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(obj2, null, "Cells", new object[2]
									{
										num5 + 4,
										num6 + num7 * 2
									}, null, null, null), null, "Value", new object[0], null, null, null)));
									object instance6 = obj2;
									object[] array3 = new object[2]
									{
										num5 + 5,
										num6
									};
									object[] arguments4 = array3;
									array2 = new bool[2] { false, true };
									object instance7 = NewLateBinding.LateGet(instance6, null, "Cells", arguments4, null, null, array2);
									if (array2[1])
									{
										num6 = (short)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(short));
									}
									left = Conversions.ToString(NewLateBinding.LateGet(instance7, null, "Value", new object[0], null, null, null));
									string left2 = Strings.UCase(Strings.Left(Strings.Trim(left) + "     ", 4));
									if (Operators.CompareString(left2, "HETP", TextCompare: false) == 0)
									{
										cPackingGeometry.HETP.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(obj2, null, "Cells", new object[2]
										{
											num5 + 5,
											num6 + num7 * 2
										}, null, null, null), null, "Value", new object[0], null, null, null)));
									}
									else
									{
										cPackingGeometry.NTSMReq.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(obj2, null, "Cells", new object[2]
										{
											num5 + 5,
											num6 + num7 * 2
										}, null, null, null), null, "Value", new object[0], null, null, null)));
									}
									cPackingGeometry.height.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(obj2, null, "Cells", new object[2]
									{
										num5 + 6,
										num6 + num7 * 2
									}, null, null, null), null, "Value", new object[0], null, null, null)));
									CFluidData fluidData = cSection.fluidData;
									fluidData.Systemfactor.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(obj2, null, "Cells", new object[2]
									{
										num5 + 7,
										num6 + num7 * 2
									}, null, null, null), null, "Value", new object[0], null, null, null)));
									fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowG.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(obj2, null, "Cells", new object[2]
									{
										num5 + 12,
										num6 + num7 * 2
									}, null, null, null), null, "Value", new object[0], null, null, null)));
									fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowG.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(obj2, null, "Cells", new object[2]
									{
										num5 + 12,
										num6 + num7 * 2 + 1
									}, null, null, null), null, "Value", new object[0], null, null, null)));
									fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowL.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(obj2, null, "Cells", new object[2]
									{
										num5 + 13,
										num6 + num7 * 2
									}, null, null, null), null, "Value", new object[0], null, null, null)));
									fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowL.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(obj2, null, "Cells", new object[2]
									{
										num5 + 13,
										num6 + num7 * 2 + 1
									}, null, null, null), null, "Value", new object[0], null, null, null)));
									fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoG.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(obj2, null, "Cells", new object[2]
									{
										num5 + 14,
										num6 + num7 * 2
									}, null, null, null), null, "Value", new object[0], null, null, null)));
									fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoG.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(obj2, null, "Cells", new object[2]
									{
										num5 + 14,
										num6 + num7 * 2 + 1
									}, null, null, null), null, "Value", new object[0], null, null, null)));
									fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoL.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(obj2, null, "Cells", new object[2]
									{
										num5 + 15,
										num6 + num7 * 2
									}, null, null, null), null, "Value", new object[0], null, null, null)));
									fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoL.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(obj2, null, "Cells", new object[2]
									{
										num5 + 15,
										num6 + num7 * 2 + 1
									}, null, null, null), null, "Value", new object[0], null, null, null)));
									fluidData.get_Alignment(CSection.eAlignment.eaTop).Sigma.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(obj2, null, "Cells", new object[2]
									{
										num5 + 16,
										num6 + num7 * 2
									}, null, null, null), null, "Value", new object[0], null, null, null)));
									fluidData.get_Alignment(CSection.eAlignment.eaBottom).Sigma.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(obj2, null, "Cells", new object[2]
									{
										num5 + 16,
										num6 + num7 * 2 + 1
									}, null, null, null), null, "Value", new object[0], null, null, null)));
									fluidData.get_Alignment(CSection.eAlignment.eaTop).EtaL.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(obj2, null, "Cells", new object[2]
									{
										num5 + 17,
										num6 + num7 * 2
									}, null, null, null), null, "Value", new object[0], null, null, null)));
									fluidData.get_Alignment(CSection.eAlignment.eaBottom).EtaL.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(obj2, null, "Cells", new object[2]
									{
										num5 + 17,
										num6 + num7 * 2 + 1
									}, null, null, null), null, "Value", new object[0], null, null, null)));
									fluidData.get_Alignment(CSection.eAlignment.eaTop).EtaG.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(obj2, null, "Cells", new object[2]
									{
										num5 + 18,
										num6 + num7 * 2
									}, null, null, null), null, "Value", new object[0], null, null, null)));
									fluidData.get_Alignment(CSection.eAlignment.eaBottom).EtaG.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(obj2, null, "Cells", new object[2]
									{
										num5 + 18,
										num6 + num7 * 2 + 1
									}, null, null, null), null, "Value", new object[0], null, null, null)));
									mdlSulcolGlobals.gProject.SectionController.AddSection(cSection);
									FormAccess.FormColConfigurator().AddPacking(cSection);
								}
								obj2 = null;
								NewLateBinding.LateCall(obj, null, "quit", new object[0], null, null, null, IgnoreReturn: true);
								obj = null;
								break;
							}
						}
						end_IL_0000_3:
						break;
					}
					num = 8;
					Cursor.Current = Cursors.Default;
					break;
					end_IL_0000:;
				}
				catch (object obj3) when (obj3 is Exception && num3 != 0 && num2 == 0)
				{
					ProjectData.SetProjectError((Exception)obj3);
					try0000_dispatch = 3833;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0000_2:
				break;
			}
			bool result = flag;
			if (num2 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		private short GetAspenStages(string aFileName, Microsoft.Office.Interop.Excel.Application theExcelSheet)
		{
			short num = 0;
			Microsoft.Office.Interop.Excel.Application application = theExcelSheet;
			checked
			{
				string expression;
				do
				{
					num = (short)(num + 1);
					expression = Conversions.ToString(NewLateBinding.LateGet(application.Cells[(short)unchecked(2 + num), (short)1], null, "Value", new object[0], null, null, null));
				}
				while (Strings.Len(expression) != 0);
				application = null;
				return (short)(num - 1);
			}
		}

		public Collection ImportAspenFile(string aFileName, ref Collection theVaporToTray, ref Collection theTSPerColumn)
		{
			Collection collection = new Collection();
			theVaporToTray = new Collection();
			theTSPerColumn = new Collection();
			Microsoft.Office.Interop.Excel.Application application = new ApplicationClass();
			application.Workbooks.Open(aFileName, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
			if (Operators.CompareString(Strings.Left(Conversions.ToString(NewLateBinding.LateGet(application.Cells[1, 1], null, "Value", new object[0], null, null, null)), 5), "Stage", TextCompare: false) == 0)
			{
				collection.Add(aFileName);
				string[] array = LoadAspenUnits(aFileName, application);
				theTSPerColumn.Add(GetAspenStages(aFileName, application), Conversions.ToString(collection[1]));
				theVaporToTray.Add(ReadAspenData(aFileName, Conversions.ToShort(theTSPerColumn[1]), array[2], array[7], application), Conversions.ToString(collection[1]));
			}
			application.Quit();
			application = null;
			return collection;
		}

		private string[] LoadAspenUnits(string aFileName, Microsoft.Office.Interop.Excel.Application theExcelSheet)
		{
			string[] array = new string[8];
			short num = (short)((Operators.CompareString(Strings.Left(Conversions.ToString(NewLateBinding.LateGet(theExcelSheet.Cells[1, 2], null, "Value", new object[0], null, null, null)), 4), "Temp", TextCompare: false) == 0) ? 2 : 0);
			Microsoft.Office.Interop.Excel.Application application = theExcelSheet;
			checked
			{
				array[1] = Conversions.ToString(NewLateBinding.LateGet(application.Cells[(short)2, (short)unchecked(1 + num) + 8], null, "Value", new object[0], null, null, null));
				array[2] = Conversions.ToString(NewLateBinding.LateGet(application.Cells[(short)2, (short)unchecked(1 + num) + 2], null, "Value", new object[0], null, null, null));
				array[3] = Conversions.ToString(NewLateBinding.LateGet(application.Cells[(short)2, (short)unchecked(1 + num) + 7], null, "Value", new object[0], null, null, null));
				array[4] = Conversions.ToString(NewLateBinding.LateGet(application.Cells[(short)2, (short)unchecked(1 + num) + 1], null, "Value", new object[0], null, null, null));
				array[5] = Conversions.ToString(NewLateBinding.LateGet(application.Cells[(short)2, (short)unchecked(1 + num) + 9], null, "Value", new object[0], null, null, null));
				array[6] = Conversions.ToString(NewLateBinding.LateGet(application.Cells[(short)2, (short)unchecked(1 + num) + 10], null, "Value", new object[0], null, null, null));
				array[7] = Conversions.ToString(NewLateBinding.LateGet(application.Cells[(short)2, (short)unchecked(1 + num) + 11], null, "Value", new object[0], null, null, null));
				application = null;
				return array;
			}
		}

		private Collection ReadAspenData(string aFileName, short aNumberOfStages, string aReferenceUnit, string aSTensionUnit, Microsoft.Office.Interop.Excel.Application theExcelSheet)
		{
			Collection collection = new Collection();
			CKeyProvider cKeyProvider = new CKeyProvider();
			string newKey = cKeyProvider.GetNewKey("FEAspenImport");
			short num = (short)((Operators.CompareString(Strings.Left(Conversions.ToString(NewLateBinding.LateGet(theExcelSheet.Cells[1, 2], null, "Value", new object[0], null, null, null)), 4), "Temp", TextCompare: false) == 0) ? 2 : 0);
			short num2 = aNumberOfStages;
			checked
			{
				CFluidElement cFluidElement;
				for (short num3 = 1; num3 <= num2; num3 = (short)unchecked(num3 + 1))
				{
					cFluidElement = new CFluidElement();
					CFluidElementWrapper cFluidElementWrapper = new CFluidElementWrapper();
					cFluidElement.Init(newKey, newKey);
					Microsoft.Office.Interop.Excel.Application application = theExcelSheet;
					if ((Operators.CompareString(aReferenceUnit, "kg/hr", TextCompare: false) == 0) | (Operators.CompareString(aReferenceUnit, "kg/sec", TextCompare: false) == 0) | (Operators.CompareString(aReferenceUnit, "kg/h", TextCompare: false) == 0))
					{
						cFluidElement.RhoG.SI = Conversions.ToDouble(NewLateBinding.LateGet(application.Cells[(short)unchecked(2 + num3), (short)unchecked(1 + num) + 8], null, "Value", new object[0], null, null, null));
						cFluidElement.FlowG.SI = Conversions.ToDouble(NewLateBinding.LateGet(application.Cells[(short)unchecked(2 + num3), (short)unchecked(1 + num) + 2], null, "Value", new object[0], null, null, null));
						cFluidElement.RhoL.SI = Conversions.ToDouble(NewLateBinding.LateGet(application.Cells[(short)unchecked(2 + num3), (short)unchecked(1 + num) + 7], null, "Value", new object[0], null, null, null));
						cFluidElement.FlowL.SI = Conversions.ToDouble(NewLateBinding.LateGet(application.Cells[(short)unchecked(2 + num3), (short)unchecked(1 + num) + 1], null, "Value", new object[0], null, null, null));
					}
					else
					{
						cFluidElement.RhoG.US = Conversions.ToDouble(NewLateBinding.LateGet(application.Cells[(short)unchecked(2 + num3), (short)unchecked(1 + num) + 8], null, "Value", new object[0], null, null, null));
						cFluidElement.FlowG.US = Conversions.ToDouble(NewLateBinding.LateGet(application.Cells[(short)unchecked(2 + num3), (short)unchecked(1 + num) + 2], null, "Value", new object[0], null, null, null));
						cFluidElement.RhoL.US = Conversions.ToDouble(NewLateBinding.LateGet(application.Cells[(short)unchecked(2 + num3), (short)unchecked(1 + num) + 7], null, "Value", new object[0], null, null, null));
						cFluidElement.FlowL.US = Conversions.ToDouble(NewLateBinding.LateGet(application.Cells[(short)unchecked(2 + num3), (short)unchecked(1 + num) + 1], null, "Value", new object[0], null, null, null));
					}
					cFluidElement.EtaL.US = Conversions.ToDouble(NewLateBinding.LateGet(application.Cells[(short)unchecked(2 + num3), (short)unchecked(1 + num) + 9], null, "Value", new object[0], null, null, null));
					cFluidElement.EtaG.US = Conversions.ToDouble(NewLateBinding.LateGet(application.Cells[(short)unchecked(2 + num3), (short)unchecked(1 + num) + 10], null, "Value", new object[0], null, null, null));
					if (Operators.CompareString(Strings.UCase(aSTensionUnit), Strings.UCase("n/m"), TextCompare: false) == 0)
					{
						cFluidElement.Sigma.SI = Conversions.ToDouble(Operators.MultiplyObject(NewLateBinding.LateGet(application.Cells[(short)unchecked(2 + num3), (short)unchecked(1 + num) + 11], null, "Value", new object[0], null, null, null), 1000));
					}
					else
					{
						cFluidElement.Sigma.SI = Conversions.ToDouble(NewLateBinding.LateGet(application.Cells[(short)unchecked(2 + num3), (short)unchecked(1 + num) + 11], null, "Value", new object[0], null, null, null));
					}
					application = null;
					CFluidElement aFluidElement = cFluidElement;
					string aIsValid = Conversions.ToString(Value: true);
					string aReplacementString = "";
					cFluidElementWrapper.Init(aFluidElement, aIsValid, ref aReplacementString);
					collection.Add(cFluidElementWrapper);
				}
				Collection result = collection;
				collection = null;
				cFluidElement = null;
				return result;
			}
		}

		public Collection ImportPro2File(string aFileName, ref Collection theColumnsVaporToTrayCollection, ref Collection theColumnsVaporFromTrayCollection, ref Collection theTSPerColumn)
		{
			Collection collection = new Collection();
			Collection pro2Columns = GetPro2Columns(aFileName);
			if (pro2Columns.Count > 0)
			{
				double pro2Version = GetPro2Version(aFileName);
				bool[] theFactorArray = LoadPro2Units(aFileName, pro2Version, pro2Columns, collection);
				GetPro2Data(aFileName, pro2Version, pro2Columns, collection, theFactorArray, ref theTSPerColumn, ref theColumnsVaporFromTrayCollection, ref theColumnsVaporToTrayCollection);
			}
			return pro2Columns;
		}

		private void GetPro2Data(string aFileName, double aVersion, Collection thePro2Columns, Collection theUnits, bool[] theFactorArray, ref Collection theTSPerColumn, ref Collection theColumnsVaporFromTray, ref Collection theColumnsVaporToTray)
		{
			Collection theVaporToTray = null;
			Collection theVaporFromTray = null;
			theTSPerColumn = new Collection();
			theColumnsVaporFromTray = new Collection();
			theColumnsVaporToTray = new Collection();
			checked
			{
				short num = (short)thePro2Columns.Count;
				for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					string text = Conversions.ToString(thePro2Columns[num2]);
					int num3 = FileSystem.FreeFile();
					FileSystem.FileOpen(num3, aFileName, OpenMode.Input);
					FindPro2TrayLoadingPage(text, num3);
					FindFirstPro2DataRow(num3);
					if (aVersion < 5.5)
					{
						ReadPro2DataVersion5(num3, text, theTSPerColumn, ref theVaporToTray, ref theVaporFromTray);
					}
					else
					{
						ReadPro2DataVersion55(num3, text, theTSPerColumn, ref theVaporToTray, ref theVaporFromTray);
					}
					string[] aUnitsArray = (string[])theUnits[text];
					theColumnsVaporFromTray.Add(CreatePro2FluidElements(theVaporFromTray, aUnitsArray, theFactorArray), text);
					theColumnsVaporToTray.Add(CreatePro2FluidElements(theVaporToTray, aUnitsArray, theFactorArray), text);
					FileSystem.FileClose(num3);
				}
			}
		}

		private void FindFirstPro2DataRow(int aFileNumber)
		{
			while (!FileSystem.EOF(1))
			{
				string value = FileSystem.LineInput(aFileNumber);
				if (Strings.InStr(Strings.LCase(value), "density") > 0)
				{
					value = FileSystem.LineInput(aFileNumber);
					value = FileSystem.LineInput(aFileNumber);
					value = FileSystem.LineInput(aFileNumber);
					break;
				}
			}
		}

		private void ReadPro2DataVersion5(int aFileNumber, string aColumnText, Collection theTSPerColumn, ref Collection theVaporToTray, ref Collection theVaporFromTray)
		{
			string text = string.Empty;
			theVaporFromTray = new Collection();
			theVaporToTray = new Collection();
			string @string = " ";
			short num = 0;
			while (!FileSystem.EOF(1))
			{
				text = FileSystem.LineInput(aFileNumber);
				text = Strings.Trim(text);
				if (Versioned.IsNumeric(Strings.Left(text, Strings.InStr(text, @string))))
				{
					if (Conversions.ToShort(Strings.Left(text, Strings.InStr(text, @string))) == 1 && num != 0)
					{
						theTSPerColumn.Add(num, aColumnText);
						break;
					}
					num = Conversions.ToShort(Strings.Left(text, Strings.InStr(text, @string)));
					theVaporToTray.Add(text);
				}
			}
			text = Strings.Trim(text);
			theVaporFromTray.Add(text);
			while (!FileSystem.EOF(1))
			{
				text = FileSystem.LineInput(aFileNumber);
				text = Strings.Trim(text);
				if (Versioned.IsNumeric(Strings.Left(text, Strings.InStr(text, @string))))
				{
					if (Conversions.ToShort(Strings.Left(text, Strings.InStr(text, @string))) >= num)
					{
						theVaporFromTray.Add(text);
						break;
					}
					theVaporFromTray.Add(text);
				}
			}
		}

		public bool ImportSultrayFile(string aFileName, bool aReverseDirection = false)
		{
			Cursor.Current = Cursors.WaitCursor;
			checked
			{
				short num = (short)FileSystem.FreeFile();
				int length = record.Length;
				FileSystem.FileOpen(num, aFileName, OpenMode.Random, OpenAccess.Default, OpenShare.Default, length);
				record[] array = new record[(int)Math.Round((double)FileSystem.LOF(num) / (double)length) + 1];
				short num2 = (short)Math.Round((double)FileSystem.LOF(num) / (double)length - 1.0);
				record record = default(record);
				bool flag = default(bool);
				for (short num3 = 1; num3 <= num2; num3 = (short)unchecked(num3 + 1))
				{
					int num4 = num3;
					ValueType Value = array[num4];
					FileSystem.FileGet(num, ref Value, num3);
					ref record reference = ref array[num4];
					ValueType valueType = Value;
					reference = ((valueType != null) ? ((record)valueType) : record);
					if ((Operators.CompareString(Strings.Trim(array[num3].TableName), "EDMINPUT", TextCompare: false) == 0) | (Operators.CompareString(Strings.Trim(array[num3].TableName), "PROJECT", TextCompare: false) == 0) | (Operators.CompareString(Strings.Trim(array[num3].TableName), "FLUID", TextCompare: false) == 0) | (Operators.CompareString(Strings.Trim(array[num3].TableName), "TRAY", TextCompare: false) == 0))
					{
						flag = false;
					}
				}
				bool result;
				if (!flag)
				{
					FileSystem.FileClose(num);
					ImportRecords(array, aReverseDirection);
					Cursor.Current = Cursors.Default;
					result = true;
				}
				else
				{
					FileSystem.FileClose(num);
					result = false;
					Interaction.MsgBox("ImportSultrayFile Error: " + Information.Err().Description, MsgBoxStyle.Critical, "Error");
					Cursor.Current = Cursors.Default;
				}
				return result;
			}
		}

		private Collection GetPro2Columns(string aFileName)
		{
			bool flag = false;
			Collection collection = new Collection();
			int num = FileSystem.FreeFile();
			FileSystem.FileOpen(num, aFileName, OpenMode.Input);
			while (!flag && !FileSystem.EOF(1))
			{
				string str = FileSystem.LineInput(num);
				if (Operators.CompareString(Strings.Mid(str, 10, 14), "COLUMN SUMMARY", TextCompare: false) != 0)
				{
					continue;
				}
				do
				{
					str = FileSystem.LineInput(num);
					if (!str.Contains("UNIT") && !str.Contains("TRAY"))
					{
						flag = true;
						break;
					}
					if (Operators.CompareString(Strings.Mid(str, 12, 4), "UNIT", TextCompare: false) == 0)
					{
						str = Strings.Trim(str);
						collection.Add(str);
					}
				}
				while (!FileSystem.EOF(1));
			}
			FileSystem.FileClose(num);
			return collection;
		}

		private void GetPro2Multiplier(ref double theLiquidMultiplier, ref double theGasMultiplier, bool[] theFaktorArray)
		{
			double num = 1000.0;
			if (theFaktorArray[1])
			{
				num = 1.0;
			}
			else if (!theFaktorArray[1] & theFaktorArray[4])
			{
				num = 1000000.0;
			}
			theGasMultiplier = num;
			num = 1000.0;
			if (theFaktorArray[2])
			{
				num = 1.0;
			}
			else if (!theFaktorArray[2] & theFaktorArray[6])
			{
				num = 1000000.0;
			}
			theLiquidMultiplier = num;
		}

		private string RemoveTrayFromPro2UnitString(string aString)
		{
			string text = Strings.Trim(aString);
			string value = Conversions.ToString(Strings.InStr(text, " "));
			return Strings.Trim(Strings.Right(text, checked((int)Math.Round((double)Strings.Len(text) - Conversions.ToDouble(value)))));
		}

		private void FindPro2TrayLoadingPage(string aColumnText, int aFileNumber)
		{
			string text = string.Empty;
			while (!FileSystem.EOF(1))
			{
				text = FileSystem.LineInput(aFileNumber);
				text = Strings.Trim(text);
				if (Operators.CompareString(Strings.Mid(text, 1, Strings.Len(text)), aColumnText, TextCompare: false) == 0)
				{
					break;
				}
			}
			string @string = "TRAY LOADING";
			checked
			{
				while (!FileSystem.EOF(1))
				{
					text = FileSystem.LineInput(aFileNumber);
					short num = (short)Strings.InStr(text, @string);
					if (num >= 1)
					{
						text = Strings.Left(text, num - 1);
						text = Strings.Trim(text);
						text = "PAGE P-" + text;
						break;
					}
				}
				@string = text;
				while (!FileSystem.EOF(1))
				{
					text = FileSystem.LineInput(aFileNumber);
					short num = (short)Strings.InStr(text, @string);
					if (num >= 1)
					{
						break;
					}
				}
			}
		}

		private bool[] LoadPro2Units(string aFileName, double aPro2Version, Collection thePro2Columns, Collection theUnitCollection)
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			string empty3 = string.Empty;
			string empty4 = string.Empty;
			string empty5 = string.Empty;
			string empty6 = string.Empty;
			string empty7 = string.Empty;
			string empty8 = string.Empty;
			string[] array = new string[8];
			bool[] array2 = new bool[7];
			short num = 1;
			checked
			{
				do
				{
					array2[num] = false;
					num = (short)unchecked(num + 1);
				}
				while (num <= 6);
				short num2 = (short)thePro2Columns.Count;
				for (short num3 = 1; num3 <= num2; num3 = (short)unchecked(num3 + 1))
				{
					empty = Conversions.ToString(thePro2Columns[num3]);
					int num4 = FileSystem.FreeFile();
					FileSystem.FileOpen(num4, aFileName, OpenMode.Input);
					FindPro2TrayLoadingPage(empty, num4);
					empty8 = "density";
					while (!FileSystem.EOF(1))
					{
						empty2 = FileSystem.LineInput(num4);
						empty2 = Strings.LCase(empty2);
						short num5 = (short)Strings.InStr(empty2, empty8);
						if (num5 >= 1)
						{
							break;
						}
					}
					empty2 = FileSystem.LineInput(num4);
					empty2 = FileSystem.LineInput(num4);
					empty3 = RemoveTrayFromPro2UnitString(empty2);
					if (aPro2Version < 5.5)
					{
						empty4 = Strings.Right(Strings.Trim(empty3), Strings.Len(Strings.Trim(empty3)) + 1 - Strings.InStr(4, Strings.Trim(empty3), "DEG C"));
						empty3 = Strings.Left(empty3, Strings.Len(empty3) - Strings.InStr(empty3, empty4));
					}
					else
					{
						empty8 = "surface";
						while (!FileSystem.EOF(1))
						{
							empty2 = FileSystem.LineInput(num4);
							empty2 = Strings.LCase(empty2);
							short num5 = (short)Strings.InStr(empty2, empty8);
							if (num5 >= 1)
							{
								break;
							}
						}
						empty2 = FileSystem.LineInput(num4);
						empty2 = FileSystem.LineInput(num4);
						empty4 = RemoveTrayFromPro2UnitString(empty2);
					}
					FileSystem.FileClose(num4);
					empty8 = "  ";
					empty5 = "[" + Strings.Trim(Strings.Left(empty3, Strings.InStr(empty3, empty8))) + "]";
					empty3 = Strings.Trim(Strings.Right(empty3, Strings.Len(empty3) - Strings.InStr(empty3, empty8)));
					empty5 = "[" + Strings.Trim(Strings.Left(empty3, Strings.InStr(empty3, empty8))) + "]";
					empty3 = Strings.Trim(Strings.Right(empty3, Strings.Len(empty3) - Strings.InStr(empty3, empty8)));
					if (aPro2Version >= 5.5)
					{
						empty3 = Strings.Trim(Strings.Right(empty3, Strings.Len(empty3) - Strings.InStr(empty3, empty8)));
					}
					empty5 = Strings.Trim(Strings.Left(empty3, Strings.InStr(empty3, empty8)));
					if ((Strings.InStr(empty5, "*") | Strings.InStr(empty5, " ")) > 1)
					{
						short num6 = ((Strings.InStr(empty5, "*") > 1) ? ((short)Strings.InStr(empty5, "*")) : ((short)Strings.InStr(empty5, " ")));
						empty6 = Strings.Trim(Strings.Left(empty5, num6 - 1));
						if ((Strings.Len(empty6) == 1) & (Operators.CompareString(empty6, "K", TextCompare: false) == 0))
						{
							array2[1] = false;
						}
						else if ((Strings.Len(empty6) == 1) & (Operators.CompareString(empty6, "M", TextCompare: false) == 0))
						{
							array2[1] = false;
							array2[3] = true;
						}
						empty5 = Strings.Right(empty5, Strings.Len(empty5) - num6);
						if ((Operators.CompareString(Strings.Trim(empty5), "KG/HR", TextCompare: false) == 0) & array2[3])
						{
							array2[4] = true;
						}
					}
					else
					{
						array2[1] = true;
					}
					if (aPro2Version >= 5.5 && Operators.CompareString(empty5, "MMLB/HR", TextCompare: false) == 0)
					{
						empty5 = Strings.Right(empty5, Strings.Len(empty5) - 2);
						array2[1] = false;
						array2[4] = true;
					}
					empty5 = (array[2] = "[" + Strings.Trim(empty5) + "]");
					empty3 = Strings.Trim(Strings.Right(empty3, Strings.Len(empty3) - Strings.InStr(empty3, empty8)));
					empty5 = (array[1] = "[" + Strings.Trim(Strings.Left(empty3, Strings.InStr(empty3, empty8))) + "]");
					empty3 = Strings.Trim(Strings.Right(empty3, Strings.Len(empty3) - Strings.InStr(empty3, empty8)));
					empty5 = (array[6] = "[" + Strings.Trim(empty3) + "]");
					empty3 = string.Empty;
					empty5 = "[" + Strings.Trim(Strings.Left(empty4, Strings.InStr(empty4, empty8))) + "]";
					empty4 = Strings.Trim(Strings.Right(empty4, Strings.Len(empty4) - Strings.InStr(empty4, empty8)));
					if (aPro2Version >= 5.5)
					{
						empty4 = Strings.Trim(Strings.Right(empty4, Strings.Len(empty4) - Strings.InStr(empty4, empty8)));
					}
					empty5 = Strings.Trim(Strings.Left(empty4, Strings.InStr(empty4, empty8)));
					if ((Strings.InStr(empty5, "*") | Strings.InStr(empty5, " ")) > 1)
					{
						short num7 = ((Strings.InStr(empty5, "*") > 1) ? ((short)Strings.InStr(empty5, "*")) : ((short)Strings.InStr(empty5, " ")));
						empty7 = Strings.Trim(Strings.Left(empty5, num7 - 1));
						if ((Strings.Len(empty7) == 1) & (Operators.CompareString(empty7, "K", TextCompare: false) == 0))
						{
							array2[2] = false;
						}
						else if ((Strings.Len(empty7) == 1) & (Operators.CompareString(empty7, "M", TextCompare: false) == 0))
						{
							array2[2] = false;
							array2[5] = true;
						}
						empty5 = Strings.Right(empty5, Strings.Len(empty5) - num7);
						if ((Operators.CompareString(Strings.Trim(empty5), "KG/HR", TextCompare: false) == 0) & array2[5])
						{
							array2[6] = true;
						}
					}
					else
					{
						array2[2] = true;
					}
					if (aPro2Version >= 5.5 && Operators.CompareString(empty5, "MMLB/HR", TextCompare: false) == 0)
					{
						empty5 = Strings.Right(empty5, Strings.Len(empty5) - 1);
						array2[2] = false;
						array2[6] = true;
					}
					empty5 = (array[4] = "[" + Strings.Trim(empty5) + "]");
					empty4 = Strings.Trim(Strings.Right(empty4, Strings.Len(empty4) - Strings.InStr(empty4, empty8)));
					empty5 = (array[3] = "[" + Strings.Trim(Strings.Left(empty4, Strings.InStr(empty4, empty8))) + "]");
					empty4 = Strings.Trim(Strings.Right(empty4, Strings.Len(empty4) - Strings.InStr(empty4, empty8)));
					empty5 = "[" + Strings.Trim(Strings.Left(empty4, Strings.InStr(empty4, empty8))) + "]";
					empty4 = Strings.Right(empty4, Strings.Len(empty4) - Strings.InStr(empty4, empty8));
					array[5] = empty5;
					empty5 = (array[7] = "[" + Strings.Trim(empty4) + "]");
					theUnitCollection.Add(array, empty);
				}
				return array2;
			}
		}

		private void ReadPro2DataVersion55(int aFileNumber, string aColumnText, Collection theTSPerColumn, ref Collection theVaporToTray, ref Collection theVaporFromTray)
		{
			string text = string.Empty;
			string empty = string.Empty;
			theVaporFromTray = new Collection();
			theVaporToTray = new Collection();
			Collection collection = new Collection();
			Collection collection2 = new Collection();
			empty = " ";
			short num = 0;
			while (!FileSystem.EOF(1))
			{
				text = FileSystem.LineInput(aFileNumber);
				text = Strings.Trim(text);
				if (Versioned.IsNumeric(Strings.Left(text, Strings.InStr(text, empty))))
				{
					if (Conversions.ToShort(Strings.Left(text, Strings.InStr(text, empty))) == 1 && num != 0)
					{
						theTSPerColumn.Add(num, aColumnText);
						break;
					}
					num = Conversions.ToShort(Strings.Left(text, Strings.InStr(text, empty)));
					theVaporToTray.Add(text);
				}
			}
			text = Strings.Trim(text);
			collection.Add(text);
			while (!FileSystem.EOF(1))
			{
				text = FileSystem.LineInput(aFileNumber);
				text = Strings.Trim(text);
				if (Versioned.IsNumeric(Strings.Left(text, Strings.InStr(text, empty))))
				{
					if (Conversions.ToShort(Strings.Left(text, Strings.InStr(text, empty))) >= num)
					{
						collection.Add(text);
						break;
					}
					collection.Add(text);
				}
			}
			while (!FileSystem.EOF(1))
			{
				text = FileSystem.LineInput(aFileNumber);
				text = Strings.Trim(text);
				if (Versioned.IsNumeric(Strings.Left(text, Strings.InStr(text, empty))))
				{
					if (Conversions.ToShort(Strings.Left(text, Strings.InStr(text, empty))) >= num)
					{
						theVaporFromTray.Add(text);
						break;
					}
					theVaporFromTray.Add(text);
				}
			}
			while (!FileSystem.EOF(1))
			{
				text = FileSystem.LineInput(aFileNumber);
				text = Strings.Trim(text);
				if (Versioned.IsNumeric(Strings.Left(text, Strings.InStr(text, empty))))
				{
					if (Conversions.ToShort(Strings.Left(text, Strings.InStr(text, empty))) >= num)
					{
						collection2.Add(text);
						break;
					}
					collection2.Add(text);
				}
			}
			theVaporToTray = MergePro2GasWithLiquidCollection(theVaporToTray, collection);
			theVaporFromTray = MergePro2GasWithLiquidCollection(theVaporFromTray, collection2);
			collection = null;
			collection2 = null;
		}

		private Collection CreatePro2FluidElements(Collection aDataCollection, string[] aUnitsArray, bool[] theFactorArray)
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			Collection collection = new Collection();
			double theLiquidMultiplier = default(double);
			double theGasMultiplier = default(double);
			GetPro2Multiplier(ref theLiquidMultiplier, ref theGasMultiplier, theFactorArray);
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = aDataCollection.GetEnumerator();
				while (enumerator.MoveNext())
				{
					string aStringToFindValue = Conversions.ToString(enumerator.Current);
					CFluidElement cFluidElement = new CFluidElement();
					CFluidElementWrapper cFluidElementWrapper = new CFluidElementWrapper();
					cFluidElement.Init(CProject.KeyProvider.GetNewKey("FePro2"), "FePro2");
					if ((Strings.InStr(Strings.UCase(aStringToFindValue), "BOILER") <= 1) & (Strings.InStr(Strings.UCase(aStringToFindValue), "ENSE") <= 1))
					{
						empty = GetNextValueFromString(ref aStringToFindValue);
						empty = GetNextValueFromString(ref aStringToFindValue);
						empty = GetNextValueFromString(ref aStringToFindValue);
						empty = GetNextValueFromString(ref aStringToFindValue);
						empty = GetNextValueFromString(ref aStringToFindValue);
						empty = Conversions.ToString(Conversions.ToDouble(empty) * theGasMultiplier);
						if (Operators.CompareString(aUnitsArray[2], "[KG/HR]", TextCompare: false) != 0)
						{
							cFluidElement.FlowG.US = Conversions.ToDouble(Strings.Format(Conversions.ToDouble(empty), "#0.0"));
						}
						else
						{
							cFluidElement.FlowG.SI = Conversions.ToDouble(Strings.Format(Conversions.ToDouble(empty), "#0.0"));
						}
						empty = GetNextValueFromString(ref aStringToFindValue);
						if (Operators.CompareString(aUnitsArray[2], "[KG/HR]", TextCompare: false) != 0)
						{
							cFluidElement.RhoG.US = Conversions.ToDouble(empty);
						}
						else
						{
							cFluidElement.RhoG.SI = Conversions.ToDouble(empty);
						}
						empty = GetNextValueFromString(ref aStringToFindValue);
						cFluidElement.EtaG.SI = Conversions.ToDouble(empty);
						empty = GetNextValueFromString(ref aStringToFindValue);
						empty = GetNextValueFromString(ref aStringToFindValue);
						empty = GetNextValueFromString(ref aStringToFindValue);
						empty = Conversions.ToString(Conversions.ToDouble(empty) * theLiquidMultiplier);
						if (Operators.CompareString(aUnitsArray[2], "[KG/HR]", TextCompare: false) != 0)
						{
							cFluidElement.FlowL.US = Conversions.ToDouble(Strings.Format(Conversions.ToDouble(empty), "#0.0"));
						}
						else
						{
							cFluidElement.FlowL.SI = Conversions.ToDouble(Strings.Format(Conversions.ToDouble(empty), "#0.0"));
						}
						empty = GetNextValueFromString(ref aStringToFindValue);
						if (Operators.CompareString(aUnitsArray[2], "[KG/HR]", TextCompare: false) != 0)
						{
							cFluidElement.RhoL.US = Conversions.ToDouble(empty);
						}
						else
						{
							cFluidElement.RhoL.SI = Conversions.ToDouble(empty);
						}
						empty = GetNextValueFromString(ref aStringToFindValue);
						cFluidElement.EtaL.SI = Conversions.ToDouble(empty);
						empty = GetNextValueFromString(ref aStringToFindValue);
						if (Operators.CompareString(aUnitsArray[7], "[N/M]", TextCompare: false) == 0)
						{
							empty = Conversions.ToString(Conversions.ToDouble(empty) * 1000.0);
						}
						cFluidElement.Sigma.SI = Conversions.ToDouble(empty);
						string aIsValid = Conversions.ToString(Value: true);
						string aReplacementString = "";
						cFluidElementWrapper.Init(cFluidElement, aIsValid, ref aReplacementString);
					}
					else
					{
						empty = GetNextValueFromString(ref aStringToFindValue);
						empty = Strings.Trim(aStringToFindValue);
						cFluidElementWrapper.Init(cFluidElement, Conversions.ToString(Value: false), ref empty);
					}
					collection.Add(cFluidElementWrapper);
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			return collection;
		}

		private string GetNextValueFromString(ref string aStringToFindValue)
		{
			aStringToFindValue = Strings.Trim(aStringToFindValue);
			string text;
			if (Strings.InStr(aStringToFindValue, " ") == 0)
			{
				text = aStringToFindValue;
			}
			else
			{
				text = Strings.Trim(Strings.Left(aStringToFindValue, Strings.InStr(aStringToFindValue, " ")));
				aStringToFindValue = Strings.Right(aStringToFindValue, checked(Strings.Len(aStringToFindValue) - Strings.InStr(aStringToFindValue, text) - Strings.Len(text)));
			}
			return mdlSupport.LocalizeStringValue(text);
		}

		private Collection MergePro2GasWithLiquidCollection(Collection aGasCollection, Collection aLiquidCollection)
		{
			Collection result = null;
			Collection collection = new Collection();
			checked
			{
				if (aGasCollection.Count == aLiquidCollection.Count)
				{
					short num = (short)aGasCollection.Count;
					for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
					{
						string text = Conversions.ToString(aGasCollection[num2]);
						if ((Strings.InStr(Strings.UCase(text), "BOILER") <= 1) & (Strings.InStr(Strings.UCase(text), "ENSE") <= 1))
						{
							text = text + " " + Strings.Right(Conversions.ToString(aLiquidCollection[num2]), Strings.Len(RuntimeHelpers.GetObjectValue(aLiquidCollection[num2])) - Strings.InStr(Conversions.ToString(aLiquidCollection[num2]), " "));
						}
						collection.Add(text);
					}
					result = collection;
				}
				return result;
			}
		}

		public double GetPro2Version(string aFileName)
		{
			bool flag = false;
			checked
			{
				short num = (short)FileSystem.FreeFile();
				FileSystem.FileOpen(num, aFileName, OpenMode.Input);
				double result = default(double);
				while (!FileSystem.EOF(1))
				{
					string value = FileSystem.LineInput(num);
					value = Strings.Trim(Strings.UCase(value));
					if (Strings.InStr(value, "VERSION") >= 1)
					{
						short num2 = (short)(Strings.InStr(value, "VERSION") + Strings.Len("VERSION") + 1);
						if (num2 > 0)
						{
							value = mdlSupport.LocalizeStringValue(Strings.Trim(Strings.Mid(value, num2, 3)));
						}
						if (Versioned.IsNumeric(value))
						{
							result = Conversions.ToDouble(value);
							flag = true;
						}
					}
					if (flag)
					{
						break;
					}
				}
				FileSystem.FileClose(num);
				return result;
			}
		}

		private bool ImportRecords(record[] records, bool aReverseDirection = false)
		{
			CFluidElement cFluidElement = null;
			CTrayGeometry cTrayGeometry = null;
			CSection cSection = null;
			Collection collection = null;
			Collection collection2 = null;
			Collection collection3 = null;
			sectionDataMapping[] array = null;
			checked
			{
				bool result;
				if (Information.UBound(records) != 0)
				{
					Dictionary<short, CSection> dictionary = null;
					string text = string.Empty;
					string text2 = string.Empty;
					short num = (short)Information.UBound(records);
					short num3 = default(short);
					double value = default(double);
					for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
					{
						switch (Strings.Trim(records[num2].TableName))
						{
						case "PROJECT":
						{
							CProjektInfo info = mdlSulcolGlobals.gProject.Info;
							switch (Strings.Trim(records[num2].fieldName))
							{
							case "APPNAME":
								info.AppName = Strings.Trim(records[num2].fieldValue);
								break;
							case "VERSIONNUMBER":
								info.VersionNumber = Conversions.ToString(Conversions.ToDouble(Strings.Trim(records[num2].fieldValue)));
								break;
							case "PROJECT_NAME":
								info.Reference = Strings.Trim(records[num2].fieldValue);
								break;
							case "ITEM":
								info.Item = Strings.Trim(records[num2].fieldValue);
								break;
							case "DATEMODIFIED":
							{
								string s = Strings.Trim(records[num2].fieldValue);
								double d = double.Parse(s);
								info.DateModified = DateTime.FromOADate(d).ToString();
								break;
							}
							case "NOTES":
								info.Notes = Strings.Trim(records[num2].fieldValue);
								break;
							case "NOTES2":
								info.Notes = info.Notes + "\r\n" + Strings.Trim(records[num2].fieldValue);
								break;
							case "SERVICE_NAME":
								info.ServiceName = Strings.Trim(records[num2].fieldValue);
								break;
							case "ENGINEER_NAME":
								info.EngineerName = Strings.Trim(records[num2].fieldValue);
								break;
							case "UnitConversionType":
								mdlSulcolGlobals.UnitTypeModel.unitType = unchecked((mdlSulcolGlobals.UnitType)Conversions.ToShort(Strings.Trim(records[num2].fieldValue)));
								break;
							}
							info = null;
							break;
						}
						case "FLUID":
							if ((cFluidElement == null) | (double.Parse(records[num2].SectionNumber) != (double)num3))
							{
								num3 = short.Parse(records[num2].SectionNumber);
								cFluidElement = new CFluidElement();
								string text3 = CProject.KeyProvider.GetNewKey("Load");
								cFluidElement.Init(text3, text3);
								if (collection == null)
								{
									collection = new Collection();
								}
								collection.Add(cFluidElement);
							}
							switch (Strings.Trim(records[num2].fieldName))
							{
							case "FLUID_NAME":
								cFluidElement.Description.RawValue = Strings.Trim(records[num2].fieldValue);
								break;
							case "VAPOR_RATE":
								cFluidElement.FlowG.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "LIQUID_RATE":
								cFluidElement.FlowL.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "VAPOR_DENSITY":
								cFluidElement.RhoG.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "LIQUID_DENSITY":
								cFluidElement.RhoL.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "LIQUID_VISCOSITY":
								cFluidElement.EtaL.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "SURFACE_TENSION":
								cFluidElement.Sigma.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "SYSTEM_FACTOR":
								value = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue)));
								break;
							}
							break;
						case "TRAY":
						{
							if ((cTrayGeometry == null) | (double.Parse(records[num2].SectionNumber) != (double)num3))
							{
								num3 = short.Parse(records[num2].SectionNumber);
								cTrayGeometry = new CTrayGeometry();
								string text3 = "Tray" + records[num2].SectionNumber;
								cTrayGeometry.Init(text3, text3);
								if (collection2 == null)
								{
									collection2 = new Collection();
								}
								collection2.Add(cTrayGeometry);
							}
							CTrayGeometry cTrayGeometry2 = cTrayGeometry;
							switch (Strings.Trim(records[num2].fieldName))
							{
							case "TRAY_NAME":
								cTrayGeometry2.GeometryName = Strings.Trim(records[num2].fieldValue);
								break;
							case "DEVICE_TYPE":
								if ((Operators.CompareString(Strings.Trim(records[num2].fieldValue), "MVGT", TextCompare: false) == 0) | (Operators.CompareString(Strings.Trim(records[num2].fieldValue), "SIEVE", TextCompare: false) == 0) | (Operators.CompareString(Strings.Trim(records[num2].fieldValue), "SNAP-IN", TextCompare: false) == 0))
								{
									cTrayGeometry2.TrayType.RawValue = "MVG";
								}
								if (Operators.CompareString(Strings.Trim(records[num2].fieldValue), "RND VALVE", TextCompare: false) == 0)
								{
									cTrayGeometry2.TrayType.RawValue = "RV-1";
								}
								else
								{
									cTrayGeometry2.TrayType.RawValue = Strings.Trim(records[num2].fieldValue);
								}
								break;
							case "DOWNCOMER_TYPE":
								switch (Strings.UCase(Strings.Trim(records[num2].fieldValue)))
								{
								case "STANDARD":
									cTrayGeometry2.DowncomerType.RawValue = "STANDARD";
									break;
								case "CARTRIDGE":
									cTrayGeometry2.DowncomerType.RawValue = "CARTRIDGE";
									break;
								case "MAX":
									cTrayGeometry2.DowncomerType.RawValue = "STANDARD";
									break;
								case "TRUNCATED":
									cTrayGeometry2.DowncomerType.RawValue = "STANDARD";
									break;
								}
								break;
							case "TOWER_INSIDE_DIAMETER":
								cTrayGeometry2.Diameter.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "HOLE_NUMBER":
								cTrayGeometry2.NumberOfPerforations.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								if (cTrayGeometry2.NumberOfPerforations.get_UnifiedValue(aForceThrough: false) < 1.0)
								{
									cTrayGeometry2.FractionalPerforation = cTrayGeometry2.NumberOfPerforations.get_UnifiedValue(aForceThrough: false);
									cTrayGeometry2.FractionalPerforationAsInput.RawValue = true;
								}
								else
								{
									cTrayGeometry2.FractionalPerforationAsInput.RawValue = false;
								}
								break;
							case "NUMBER_OF_PASSES":
								cTrayGeometry2.NumberOfPasses.set_RawValue(aForceThrough: false, Conversions.ToShort(Strings.Trim(records[num2].fieldValue)));
								break;
							case "TRAY_SPACING":
								cTrayGeometry2.TraySpacing.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "TRAY_THICKNESS":
								cTrayGeometry2.Thickness.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "VALVE_LIFT":
								cTrayGeometry2.ValveLift.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "VALVE_THICKNESS":
								cTrayGeometry2.ValveThickness.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_SD_DIST":
								cTrayGeometry2.OffCenterDistanceTop.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_SD_SPOUT_AREA":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).SpoutArea.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								cTrayGeometry2.DCSpoutArea.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_SD_TOP_WIDTH":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).TopWidth.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_SD_BTM_WIDTH":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).BottomWidth.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_SD_REC_PAN_DEPTH":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).RecessedPanDepth.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_SD_REC_PAN_WIDTH":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).RecessedPanWidth.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_SD_OUT_WIER_HT":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).OutletWeirHeight.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_SD_IN_WIER_HT":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).InletWeirHeight.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_SD_OUT_WIER_LGTH":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).OutletWeirPicketing.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_SD_RADIUS":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).HasRadiusTips.RawValue = Conversions.ToBoolean(Strings.Trim(records[num2].fieldValue));
								break;
							case "DN_SD_UNDRFLOW_CLR":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsSide).ClearanceHeight.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_CT_TOP_WIDTH":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).TopWidth.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_CT_BTM_WIDTH":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).BottomWidth.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_CT_REC_PAN_DEPTH":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).RecessedPanDepth.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_CT_REC_PAN_WIDTH":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).RecessedPanWidth.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_CT_OUT_WIER_HT":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirHeight.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_CT_IN_WIER_HT":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).InletWeirHeight.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_CT_OUT_WIER_LGTH":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).OutletWeirPicketing.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_CT_RADIUS":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).HasRadiusTips.RawValue = Conversions.ToBoolean(Strings.Trim(records[num2].fieldValue));
								break;
							case "DN_CT_UNDRFLOW_CLR":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsCenter).ClearanceHeight.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_OC_TOP_WIDTH":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).TopWidth.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_OC_BTM_WIDTH":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).BottomWidth.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_OC_REC_PAN_DEPTH":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).RecessedPanDepth.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_OC_REC_PAN_WIDTH":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).RecessedPanWidth.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_OC_OUT_WIER_HT":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirHeight.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_OC_IN_WIER_HT":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).InletWeirHeight.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_OC_OUT_WIER_LGTH":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirPicketingInboard.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).OutletWeirPicketingOutboard.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "DN_OC_RADIUS":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).HasRadiusTips.RawValue = Conversions.ToBoolean(Strings.Trim(records[num2].fieldValue));
								break;
							case "DN_OC_UNDERFLOW_CLR":
								cTrayGeometry2.get_downcomer(mdlSulcolGlobals.eDowncomerSide.dcsOffCenter).ClearanceHeight.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "SBW_B":
								cTrayGeometry2.SweptBackB.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "SBW_S":
								cTrayGeometry2.SweptBackS.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "SBW_A":
								cTrayGeometry2.SweptBackA.set_UnifiedValue(aForceThrough: false, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Strings.Trim(records[num2].fieldValue))));
								break;
							case "BOOLSWEPTBACK":
								if (Conversions.ToBoolean(Strings.Trim(records[num2].fieldValue)))
								{
									cTrayGeometry2.WeirType.RawValue = "Swept Back";
								}
								else
								{
									cTrayGeometry2.WeirType.RawValue = "Normal";
								}
								break;
							case "PKGTRAYS":
								cTrayGeometry2.CartridgeIndex.set_RawValue(aForceThrough: false, Conversions.ToShort(Strings.Trim(records[num2].fieldValue)));
								if (cTrayGeometry2.CartridgeIndex.get_RawValue(aForceThrough: false) > 0)
								{
									cTrayGeometry2.DowncomerType.RawValue = "CARTRIDGE";
								}
								break;
							}
							cTrayGeometry2 = null;
							break;
						}
						case "EDMINPUT":
						{
							if ((cSection == null) | (double.Parse(records[num2].SectionNumber) != (double)num3))
							{
								num3 = short.Parse(records[num2].SectionNumber);
								array = (sectionDataMapping[])Utils.CopyArray(array, new sectionDataMapping[int.Parse(records[num2].SectionNumber) + 1]);
							}
							CSection cSection2 = cSection;
							switch (Strings.Trim(records[num2].fieldName))
							{
							case "DESCRIPTION_1":
								text = Strings.Trim(records[num2].fieldValue);
								break;
							case "DESCRIPTION_2":
								text2 = Strings.Trim(records[num2].fieldValue);
								break;
							case "VAP_FLOW_M":
								array[int.Parse(records[num2].SectionNumber)].GasFlowMultiplier = Conversions.ToDouble(Strings.Trim(records[num2].fieldValue));
								break;
							case "LIQ_FLOW_M":
								array[int.Parse(records[num2].SectionNumber)].LiquidFlowMultiplier = Conversions.ToDouble(Strings.Trim(records[num2].fieldValue));
								break;
							case "FLUIDNAMEINDEX":
							{
								short fluidIndex = Conversions.ToShort(Strings.Trim(records[num2].fieldValue));
								array[int.Parse(records[num2].SectionNumber)].FluidIndex = fluidIndex;
								break;
							}
							case "FLUID_NAME":
								array[int.Parse(records[num2].SectionNumber)].FluidName = Strings.Trim(records[num2].fieldValue);
								break;
							case "TRAYNAMEINDEX":
							{
								short num4 = Conversions.ToShort(Strings.Trim(records[num2].fieldValue));
								array[int.Parse(records[num2].SectionNumber)].GeometryIndex = num4;
								if (dictionary == null)
								{
									dictionary = new Dictionary<short, CSection>();
								}
								if (!dictionary.ContainsKey(num4))
								{
									cSection = new CSection();
									cSection.Init(CSection.eSectionType.stTRAY);
									cSection.sectionRemark.RawValue = text + " " + text2;
									cSection.GeometryData = (IGeometry)collection2[num4];
									cSection.fluidData.Clear();
									cSection.fluidData.Systemfactor.set_UnifiedValue(aForceThrough: false, value);
									cSection.trayCases.Clear();
									if (collection3 == null)
									{
										collection3 = new Collection();
									}
									collection3.Add(cSection);
									dictionary.Add(num4, cSection);
								}
								cFluidElement = (CFluidElement)NewLateBinding.LateGet(collection[array[int.Parse(records[num2].SectionNumber)].FluidIndex], null, "Copy", new object[0], null, null, null);
								CSection cSection3 = dictionary[num4];
								cSection3.AddTrayCase(cSection3.fluidData.Add(cFluidElement), (short)Math.Round(array[int.Parse(records[num2].SectionNumber)].GasFlowMultiplier * 100.0), (short)Math.Round(array[int.Parse(records[num2].SectionNumber)].LiquidFlowMultiplier * 100.0));
								cSection3 = null;
								cFluidElement.Description.RawValue = array[int.Parse(records[num2].SectionNumber)].FluidName;
								break;
							}
							}
							cSection2 = null;
							break;
						}
						}
					}
					short num5;
					short num6;
					short num7;
					if (aReverseDirection)
					{
						num5 = (short)collection3.Count;
						num6 = 1;
						num7 = -1;
					}
					else
					{
						num5 = 1;
						num6 = (short)collection3.Count;
						num7 = 1;
					}
					short num8 = num5;
					short num9 = num6;
					short num10 = num7;
					short num11 = num9;
					short num12 = num8;
					while (((num10 >> 15) ^ num12) <= ((num10 >> 15) ^ num11))
					{
						cSection = (CSection)collection3[num12];
						mdlSulcolGlobals.Calculate(cSection, aForce: true);
						cSection.TrayGeometryData.MaterialType.WarningMessage = "Please verify after import!";
						cSection.TrayGeometryData.NumberOfTrays.WarningMessage = "Please verify after import!";
						mdlSulcolGlobals.gProject.SectionController.AddSection(cSection);
						FormAccess.FormColConfigurator().AddTray(cSection);
						num12 = (short)unchecked(num12 + num10);
					}
					Cursor.Current = Cursors.Default;
					result = true;
					cFluidElement = null;
					cTrayGeometry = null;
					cSection = null;
					collection = null;
					collection2 = null;
					collection3 = null;
					dictionary = null;
					array = null;
				}
				else
				{
					result = false;
					Interaction.MsgBox("ImportBinaryFileToClass Error", MsgBoxStyle.Critical, "Error Loading File");
					Cursor.Current = Cursors.Default;
					cFluidElement = null;
					cTrayGeometry = null;
					cSection = null;
					collection = null;
					collection2 = null;
					collection3 = null;
					Dictionary<short, CSection> dictionary = null;
					array = null;
				}
				return result;
			}
		}

		private void ClassInitialize()
		{
		}

		public CImporter()
		{
			ClassInitialize();
		}

		public void ImportSultechFile(string aFileName, CSketchParams aSketchParams)
		{
			string Value = string.Empty;
			string Value2 = string.Empty;
			string Value3 = string.Empty;
			string Value4 = string.Empty;
			string Value5 = string.Empty;
			string empty = string.Empty;
			object Value6 = null;
			object Value7 = null;
			object Value8 = null;
			object Value9 = null;
			object Value10 = null;
			object Value11 = null;
			object Value12 = null;
			CSection cSection = null;
			CDistributor cDistributor = null;
			InternalBase internalBase = null;
			CCollector cCollector = null;
			InternalBase internalBase2 = null;
			CDrawoffLiquid cDrawoffLiquid = null;
			CDrawoffGas cDrawoffGas = null;
			InternalBase internalBase3 = null;
			InternalBase internalBase4 = null;
			CManhole cManhole = null;
			IColumnElement columnElement = null;
			CFeedLiquid cFeedLiquid = null;
			InternalBase internalBase5 = null;
			CFeedGas cFeedGas = null;
			InternalBase internalBase6 = null;
			CSupport cSupport = null;
			InternalBase internalBase7 = null;
			checked
			{
				short num = default(short);
				try
				{
					empty = aFileName;
					num = (short)FileSystem.FreeFile();
					FileSystem.FileOpen(num, empty, OpenMode.Input);
					FileSystem.Input(num, ref Value5);
					FileSystem.Input(num, ref Value4);
					if (!Value5.Contains("SULTECH DATA FILE"))
					{
						MessageBox.Show("This file is not a valid Sultech 5.5 file.", "Invalid File", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return;
					}
					FileSystem.Input(num, ref Value6);
					FileSystem.Input(num, ref Value7);
					FileSystem.Input(num, ref Value8);
					FileSystem.Input(num, ref Value9);
					FileSystem.Input(num, ref Value10);
					mdlSulcolGlobals.gProject.Info.Reference = Conversions.ToString(Value6);
					mdlSulcolGlobals.gProject.Info.ProjectNumber = Conversions.ToString(Value7);
					mdlSulcolGlobals.gProject.Info.EngineerName = Conversions.ToString(Value8);
					aSketchParams.type_colf = Conversions.ToBoolean(Value9);
					if (aSketchParams.type_colf)
					{
						aSketchParams.ForcedColumnType = CSketchParams.eColumnType.ctManhole;
					}
					else
					{
						aSketchParams.ForcedColumnType = CSketchParams.eColumnType.ctFlansch;
					}
					short num2 = Conversions.ToShort(Value10);
					FileSystem.Input(num, ref Value6);
					mdlSulcolGlobals.gProject.Info.Customer = Conversions.ToString(Value6);
					FileSystem.Input(num, ref Value6);
					FileSystem.Input(num, ref Value7);
					FileSystem.Input(num, ref Value8);
					mdlSulcolGlobals.gProject.Info.Item = Conversions.ToString(Value6);
					mdlSulcolGlobals.gProject.Info.ColumnNumber = Conversions.ToString(Value7);
					mdlSulcolGlobals.gProject.Info.TopPressure.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value8)));
					FileSystem.Input(num, ref Value6);
					FileSystem.Input(num, ref Value7);
					FileSystem.Input(num, ref Value8);
					FileSystem.Input(num, ref Value9);
					short num3 = Conversions.ToShort(Value6);
					FileSystem.Input(num, ref Value6);
					FileSystem.Input(num, ref Value7);
					if (Conversions.ToBoolean(Value6))
					{
						mdlSulcolGlobals.UnitTypeModel.unitType = mdlSulcolGlobals.UnitType.US;
					}
					else
					{
						mdlSulcolGlobals.UnitTypeModel.unitType = mdlSulcolGlobals.UnitType.SI;
					}
					mdlSulcolGlobals.gProject.SectionController.ClearAll();
					FormAccess.FormColConfigurator().ClearSections();
					short num4 = num3;
					for (short num5 = 1; num5 <= num4; num5 = (short)unchecked(num5 + 1))
					{
						cSection = new CSection();
						cSection.Init(CSection.eSectionType.stPacking);
						cDistributor = (CDistributor)cSection.SectionInternals.Internals[Conversions.ToString(0)];
						internalBase = cDistributor;
						cCollector = (CCollector)cSection.SectionInternals.Internals[Conversions.ToString(1)];
						internalBase2 = cCollector;
						cSupport = (CSupport)cSection.SectionInternals.Internals[Conversions.ToString(2)];
						internalBase7 = cSupport;
						cManhole = (CManhole)cSection.SectionInternals.Internals[Conversions.ToString(3)];
						columnElement = cManhole;
						cFeedGas = (CFeedGas)cSection.SectionInternals.Internals[Conversions.ToString(4)];
						cFeedLiquid = (CFeedLiquid)cSection.SectionInternals.Internals[Conversions.ToString(5)];
						internalBase6 = cFeedGas;
						internalBase5 = cFeedLiquid;
						cDrawoffLiquid = (CDrawoffLiquid)cSection.SectionInternals.Internals[Conversions.ToString(7)];
						internalBase3 = cDrawoffLiquid;
						CPackingGeometry packingGeometryData = cSection.PackingGeometryData;
						FileSystem.Input(num, ref Value6);
						packingGeometryData.Diameter.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6))) * 1000.0;
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						short num6 = Conversions.ToShort(Value6);
						if (packingGeometryData.NoOfM250XLayers != null)
						{
							packingGeometryData.NoOfM250XLayers.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value7)));
						}
						FileSystem.Input(num, ref Value6);
						packingGeometryData.PackingType.RawValue = Conversions.ToString(Value6);
						if (unchecked(num6 == 49 || num6 == 61))
						{
							FileSystem.Input(num, ref Value6);
							FileSystem.Input(num, ref Value7);
							FileSystem.Input(num, ref Value8);
							packingGeometryData.Thickness.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
							packingGeometryData.CatalystProperties.Size.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value7)));
							packingGeometryData.CatalystProperties.Porosity.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value8)));
						}
						else
						{
							FileSystem.Input(num, ref Value6);
							packingGeometryData.Thickness.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
						}
						FileSystem.Input(num, ref Value6);
						packingGeometryData.MaterialType.RawValue = Conversions.ToString(Value6);
						FileSystem.Input(num, ref Value6);
						packingGeometryData.NTSReq.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
						packingGeometryData.HeightIsCalculated.RawValue = false;
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						FileSystem.Input(num, ref Value8);
						packingGeometryData.height.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
						cSection.fluidData.Systemfactor.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value7)));
						packingGeometryData.HasHalfHeight.RawValue = Conversions.ToBoolean(Value8);
						packingGeometryData = null;
						CPackingResult calculatedResult = cSection.CalculatedResult;
						FileSystem.Input(num, ref Value6);
						calculatedResult.get_ResCase(CSection.eCase.ecDesign).AverageHoldup.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						calculatedResult.Weight.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value7)));
						FileSystem.Input(num, ref Value6);
						calculatedResult = null;
						CFluidData fluidData = cSection.fluidData;
						ReadOne(num, fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowG);
						ReadOne(num, fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowL);
						ReadOne(num, fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoG);
						ReadOne(num, fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoL);
						ReadOne(num, fluidData.get_Alignment(CSection.eAlignment.eaTop).Sigma);
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						fluidData.get_Alignment(CSection.eAlignment.eaTop).EtaL.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
						fluidData.get_Alignment(CSection.eAlignment.eaTop).EtaG.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value7)));
						fluidData = null;
						CPackingResult calculatedResult2 = cSection.CalculatedResult;
						ReadOneAndTrash(num);
						ReadOneAndTrash(num);
						ReadOneAndTrash(num);
						calculatedResult2 = null;
						CFluidData fluidData2 = cSection.fluidData;
						ReadOne(num, fluidData2.get_Alignment(CSection.eAlignment.eaBottom).FlowG);
						ReadOne(num, fluidData2.get_Alignment(CSection.eAlignment.eaBottom).FlowL);
						ReadOne(num, fluidData2.get_Alignment(CSection.eAlignment.eaBottom).RhoG);
						ReadOne(num, fluidData2.get_Alignment(CSection.eAlignment.eaBottom).RhoL);
						ReadOne(num, fluidData2.get_Alignment(CSection.eAlignment.eaBottom).Sigma);
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						fluidData2.get_Alignment(CSection.eAlignment.eaBottom).EtaL.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
						fluidData2.get_Alignment(CSection.eAlignment.eaBottom).EtaG.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value7)));
						fluidData2 = null;
						CPackingResult calculatedResult3 = cSection.CalculatedResult;
						ReadOneAndTrash(num);
						ReadOneAndTrash(num);
						ReadOneAndTrash(num);
						ReadOneAndTrash(num);
						ReadOneAndTrash(num);
						ReadOneAndTrash(num);
						ReadOneAndTrash(num);
						calculatedResult3 = null;
						FileSystem.Input(num, ref Value6);
						cSection.IsSupply.RawValue = Conversions.ToBoolean(Value6);
						CDistributor cDistributor2 = cDistributor;
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						if (Operators.ConditionalCompareObjectEqual(Value7, "VSL", TextCompare: false))
						{
							Interaction.MsgBox(mdlSulcolGlobals.note[96]);
							Value7 = "VSI";
						}
						internalBase.InternalType.RawValue = TranslateImportedInternalType(Conversions.ToString(Value7));
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						cDistributor2.DripPointDensity.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value7)));
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						FileSystem.Input(num, ref Value8);
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						FileSystem.Input(num, ref Value8);
						FileSystem.Input(num, ref Value9);
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						cDistributor2.Height1.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						cSection.Mixed.RawValue = Conversions.ToBoolean(Value7);
						FileSystem.Input(num, ref Value6);
						cDistributor2.NoOfMC.set_RawValue(aForceThrough: false, Conversions.ToShort(Value6));
						FileSystem.Input(num, ref Value6);
						cDistributor2.Height2.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
						ReadOneAndTrash(num);
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						FileSystem.Input(num, ref Value8);
						FileSystem.Input(num, ref Value9);
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						FileSystem.Input(num, ref Value8);
						FileSystem.Input(num, ref Value9);
						FileSystem.Input(num, ref Value10);
						CStringValue design = cDistributor2.Design;
						short design_index = Conversions.ToShort(Value7);
						design.RawValue = mdlInternalsCalc.zuw_designindex_designtxt(ref design_index);
						cDistributor2.HasMixingSystem.RawValue = Conversion.Val(RuntimeHelpers.GetObjectValue(Value8)) != 0.0;
						cDistributor2.FoamingSystem.RawValue = Conversion.Val(RuntimeHelpers.GetObjectValue(Value9)) != 0.0;
						cDistributor2.FreeAreaInPercent.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Value10.ToString()));
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						FileSystem.Input(num, ref Value8);
						FileSystem.Input(num, ref Value9);
						cDistributor2.HeightOverPacking.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
						cDistributor2.Overlap.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value7)));
						cDistributor2.NozzleType.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value8)));
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						internalBase.Material.RawValue = Conversions.ToString(Value7);
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						cDistributor2.Quality.RawValue = Conversions.ToString(Value7);
						ReadOne(num, cDistributor2.Lmax);
						if (cDistributor2.Lmax.US == 0.0)
						{
							cDistributor2.Lmax.US = 120.0;
						}
						ReadOne(num, cDistributor2.Lsl);
						ReadOne(num, cDistributor2.Lmin);
						if (cDistributor2.Lmin.US == 0.0)
						{
							cDistributor2.Lmin.US = 60.0;
						}
						FileSystem.Input(num, ref Value6);
						internalBase.Supply.RawValue = Conversions.ToBoolean(Value6);
						ReadOneAndTrash(num);
						cDistributor2 = null;
						CCollector cCollector2 = cCollector;
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						internalBase2.InternalType.RawValue = TranslateImportedInternalType(Conversions.ToString(Value7));
						ReadOneAndTrash(num);
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						FileSystem.Input(num, ref Value8);
						FileSystem.Input(num, ref Value9);
						FileSystem.Input(num, ref Value10);
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						FileSystem.Input(num, ref Value8);
						FileSystem.Input(num, ref Value9);
						cCollector2.FreeAreaInPercent.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
						internalBase3.InternalType.RawValue = TranslateImportedInternalType(Conversions.ToString(Value7));
						cDrawoffLiquid.NozzleDiameter.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value8)));
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						FileSystem.Input(num, ref Value8);
						FileSystem.Input(num, ref Value9);
						FileSystem.Input(num, ref Value10);
						FileSystem.Input(num, ref Value11);
						FileSystem.Input(num, ref Value12);
						if (Strings.Len(RuntimeHelpers.GetObjectValue(Value8)) != 0)
						{
							cCollector2.SKType.RawValue = Conversions.ToString(Value8);
						}
						if (Strings.Len(RuntimeHelpers.GetObjectValue(Value9)) != 0)
						{
							cCollector2.ChimneyHat.RawValue = Conversions.ToString(Value9);
						}
						if (Strings.Len(RuntimeHelpers.GetObjectValue(Value10)) != 0)
						{
							cCollector2.ResidenceTime.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Value10.ToString()));
						}
						if (Strings.Len(RuntimeHelpers.GetObjectValue(Value11)) != 0)
						{
							cCollector2.BeamHeight.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Value11.ToString()));
						}
						if (Strings.Len(RuntimeHelpers.GetObjectValue(Value12)) != 0)
						{
							cCollector2.NumberOfBeams.set_RawValue(aForceThrough: false, Conversions.ToShort(Value12));
						}
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						internalBase2.Material.RawValue = Conversions.ToString(Value7);
						FileSystem.Input(num, ref Value6);
						internalBase2.Supply.RawValue = Conversions.ToBoolean(Value6);
						cCollector2 = null;
						CManhole cManhole2 = cManhole;
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						cManhole.ManholeDiameter.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
						columnElement.Visible = Conversions.ToBoolean(Value7);
						FileSystem.Input(num, ref Value6);
						if (num5 == num3)
						{
							internalBase6.InternalType.RawValue = mdlSulcolGlobals.gasfeed_type[num2 + 1];
						}
						else
						{
							internalBase6.InternalType.RawValue = mdlSulcolGlobals.gasfeed_type[Conversions.ToInteger(Value6)];
						}
						FileSystem.Input(num, ref Value6);
						internalBase5.InternalType.RawValue = mdlSulcolGlobals.liqfeed_type[Conversions.ToInteger(Value6)];
						FileSystem.Input(num, ref Value6);
						if (num5 < num3)
						{
							if (Operators.CompareString(internalBase6.InternalType.RawValue, "NONE", TextCompare: false) == 0)
							{
								cFeedGas.NozzleDiameter.SI = 0.0;
							}
							else
							{
								cFeedGas.NozzleDiameter.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
							}
						}
						FileSystem.Input(num, ref Value6);
						cFeedLiquid.NozzleDiameter.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
						ReadOneAndTrash(num);
						ReadOneAndTrash(num);
						cManhole2 = null;
						InternalBase internalBase8 = internalBase7;
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						internalBase8.InternalType.RawValue = TranslateImportedInternalType(Conversions.ToString(Value7));
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value6);
						FileSystem.Input(num, ref Value7);
						internalBase8.Material.RawValue = Conversions.ToString(Value7);
						ReadOneAndTrash(num);
						ReadOneAndTrash(num);
						ReadOneAndTrash(num);
						FileSystem.Input(num, ref Value);
						internalBase8.Supply.RawValue = Conversions.ToBoolean(Strings.Left(Value, 1));
						if (Strings.Len(Value) > 1)
						{
							cSupport.BeamSupply.RawValue = Conversions.ToBoolean(Strings.Mid(Value, 2, 1));
						}
						else
						{
							cSupport.BeamSupply.RawValue = false;
						}
						ReadOneAndTrash(num);
						ReadOneAndTrash(num);
						ReadOneAndTrash(num);
						ReadOneAndTrash(num);
						internalBase8 = null;
						FileSystem.Input(num, ref Value6);
						cSection.sectionRemark.RawValue = Conversions.ToString(Value6);
						ReadOneAndTrash(num);
						ReadOneAndTrash(num);
						ReadOneAndTrash(num);
						mdlSulcolGlobals.gProject.SectionController.AddSection(cSection);
						FormAccess.FormColConfigurator().AddPacking(cSection);
					}
					cSection = null;
					cDistributor = null;
					internalBase = null;
					cCollector = null;
					cDrawoffLiquid = null;
					internalBase3 = null;
					internalBase2 = null;
					cManhole = null;
					cFeedGas = null;
					cFeedLiquid = null;
					columnElement = null;
					internalBase6 = null;
					internalBase5 = null;
					cSupport = null;
					internalBase7 = null;
					IEnumerator enumerator = default(IEnumerator);
					try
					{
						enumerator = mdlSulcolGlobals.gProject.SectionController.sections.GetEnumerator();
						while (enumerator.MoveNext())
						{
							cSection = (CSection)enumerator.Current;
							mdlSulcolGlobals.Calculate(cSection, aForce: true);
							if (cSection.IsLast())
							{
								cFeedGas = (CFeedGas)cSection.SectionInternals.Internals[Conversions.ToString(4)];
								CFeedGas cFeedGas2 = cFeedGas;
								cFeedGas2.NozzleDiameter.SI = mdlInternalsCalc.CalculateGasInletDiameter(cSection.GetInternalVars());
								cFeedGas2 = null;
								cFeedGas = null;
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
					cSection = mdlInternalsCalc.CalculateAllInternals();
					if (cSection == null)
					{
						mdlInternalsCalc.CalculateAllPositionAndHeights();
					}
					CPumparound cPumparound = null;
					if (!FileSystem.EOF(num))
					{
						FileSystem.Input(num, ref Value2);
						switch (Value2)
						{
						case "Pumparound":
						{
							short Value13 = default(short);
							FileSystem.Input(num, ref Value13);
							short num7 = Value13;
							for (short num5 = 1; num5 <= num7; num5 = (short)unchecked(num5 + 1))
							{
								FileSystem.Input(num, ref Value2);
								if (Operators.CompareString(Value2, "Pumparound Nr.: " + Conversions.ToString(unchecked((int)num5)), TextCompare: false) == 0)
								{
									cPumparound = new CPumparound();
									CPumparound cPumparound2 = cPumparound;
									FileSystem.Input(num, ref Value2);
									FileSystem.Input(num, ref Value6);
									cPumparound2.GasTopTemperature.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
									FileSystem.Input(num, ref Value2);
									FileSystem.Input(num, ref Value6);
									cPumparound2.GasBottomTemperature.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
									FileSystem.Input(num, ref Value2);
									FileSystem.Input(num, ref Value6);
									cPumparound2.LiquidTopTemperature.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
									FileSystem.Input(num, ref Value2);
									FileSystem.Input(num, ref Value6);
									cPumparound2.LiquidBottomTemperature.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
									FileSystem.Input(num, ref Value2);
									FileSystem.Input(num, ref Value6);
									cPumparound2.Duty.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
									FileSystem.Input(num, ref Value2);
									FileSystem.Input(num, ref Value6);
									cPumparound2.TopSectionNumber.set_RawValue(aForceThrough: false, Conversions.ToShort(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6))));
									FileSystem.Input(num, ref Value2);
									FileSystem.Input(num, ref Value6);
									cPumparound2.BottomSectionNumber.set_RawValue(aForceThrough: false, Conversions.ToShort(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6))));
									FileSystem.Input(num, ref Value2);
									FileSystem.Input(num, ref Value6);
									FileSystem.Input(num, ref Value2);
									FileSystem.Input(num, ref Value6);
									FileSystem.Input(num, ref Value2);
									FileSystem.Input(num, ref Value6);
									cPumparound2 = null;
								}
								cPumparound.Id = CProject.KeyProvider.GetNewKey("PA");
								CColumn column = mdlSulcolGlobals.gProject.Column;
								CPumparound aPumparound = cPumparound;
								CPumparoundResult aPumparoundResult = null;
								column.AddPumparound(aPumparound, ref aPumparoundResult);
							}
							mdlPumparound.CalculateAllPumparounds();
							if (FileSystem.EOF(num))
							{
								break;
							}
							FileSystem.Input(num, ref Value2);
							if (Operators.CompareString(Value2, "Nozzle", TextCompare: false) == 0)
							{
								goto case "Nozzle";
							}
							if (Operators.CompareString(Value2, "Feeds", TextCompare: false) != 0)
							{
								break;
							}
							goto case "Feeds";
						}
						case "Nozzle":
							FileSystem.Input(num, ref Value2);
							FileSystem.Input(num, ref Value3);
							if (mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntDistributorLiquidFeed, 1) != null)
							{
								mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntDistributorLiquidFeed, 1).Size.SI = Conversions.ToDouble(Value3);
							}
							FileSystem.Input(num, ref Value2);
							FileSystem.Input(num, ref Value3);
							if (Conversion.Val(Value3) == 0.0)
							{
								mdlSulcolGlobals.gProject.Column.RemoveNozzleDescription(mdlSketch.NozzleType.ntGasDrawoff, (short)(num3 + 1));
							}
							else
							{
								mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntGasDrawoff, (short)(num3 + 1)).Size.SI = Conversions.ToDouble(Value3);
							}
							FileSystem.Input(num, ref Value2);
							FileSystem.Input(num, ref Value3);
							if (Conversions.ToDouble(Value3) > 0.0)
							{
								mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntGasFeed, num3).Size.SI = Conversions.ToDouble(Value3);
							}
							FileSystem.Input(num, ref Value2);
							FileSystem.Input(num, ref Value3);
							if (Conversion.Val(Value3) == 0.0)
							{
								mdlSulcolGlobals.gProject.Column.RemoveNozzleDescription(mdlSketch.NozzleType.ntLiquidDrawoff, 0);
							}
							else
							{
								mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntLiquidDrawoff, 0).Size.SI = Conversions.ToDouble(Value3);
							}
							if (FileSystem.EOF(num))
							{
								break;
							}
							FileSystem.Input(num, ref Value2);
							if (Operators.CompareString(Value2, "Feeds", TextCompare: false) != 0)
							{
								break;
							}
							goto case "Feeds";
						case "Feeds":
						{
							short num8 = num3;
							for (short num5 = 1; num5 <= num8; num5 = (short)unchecked(num5 + 1))
							{
								cSection = (CSection)mdlSulcolGlobals.gProject.SectionController.sections[num5];
								cFeedLiquid = (CFeedLiquid)cSection.SectionInternals.Internals[Conversions.ToString(5)];
								internalBase5 = cFeedLiquid;
								cFeedGas = (CFeedGas)cSection.SectionInternals.Internals[Conversions.ToString(4)];
								internalBase6 = cFeedGas;
								cDrawoffGas = (CDrawoffGas)cSection.SectionInternals.Internals[Conversions.ToString(6)];
								internalBase4 = cDrawoffGas;
								cDrawoffLiquid = (CDrawoffLiquid)cSection.SectionInternals.Internals[Conversions.ToString(7)];
								internalBase3 = cDrawoffLiquid;
								FileSystem.Input(num, ref Value2);
								FileSystem.Input(num, ref Value2);
								FileSystem.Input(num, ref Value2);
								FileSystem.Input(num, ref Value6);
								FileSystem.Input(num, ref Value2);
								FileSystem.Input(num, ref Value7);
								internalBase5.InternalType.RawValue = TranslateImportedInternalType(Conversions.ToString(Value6));
								if (num5 < num3)
								{
									internalBase6.InternalType.RawValue = Conversions.ToString(Value7);
								}
								FileSystem.Input(num, ref Value2);
								FileSystem.Input(num, ref Value6);
								FileSystem.Input(num, ref Value2);
								FileSystem.Input(num, ref Value7);
								if (Operators.ConditionalCompareObjectGreater(Value6, 0, TextCompare: false))
								{
									cFeedLiquid.NozzleDiameter.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
								}
								if (num5 < num3)
								{
									cFeedGas.NozzleDiameter.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value7)));
								}
								FileSystem.Input(num, ref Value2);
								FileSystem.Input(num, ref Value6);
								FileSystem.Input(num, ref Value2);
								FileSystem.Input(num, ref Value7);
								cFeedLiquid.LiquidFeedRate.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
								cFeedGas.GasFeedRate.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value7)));
								FileSystem.Input(num, ref Value2);
								FileSystem.Input(num, ref Value6);
								FileSystem.Input(num, ref Value2);
								FileSystem.Input(num, ref Value7);
								cFeedLiquid.LiquidFeedDensity.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
								cFeedGas.GasFeedDensity.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value7)));
								FileSystem.Input(num, ref Value2);
								FileSystem.Input(num, ref Value6);
								FileSystem.Input(num, ref Value2);
								FileSystem.Input(num, ref Value6);
								if (Strings.Len(RuntimeHelpers.GetObjectValue(Value6)) != 0)
								{
									cFeedLiquid.FlashSystem.RawValue = Conversions.ToString(Value6);
								}
								FileSystem.Input(num, ref Value2);
								FileSystem.Input(num, ref Value6);
								cFeedLiquid.RingPipeTemperature.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
								FileSystem.Input(num, ref Value2);
								FileSystem.Input(num, ref Value6);
								cFeedLiquid.PressureAtBoilingPoint.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
								FileSystem.Input(num, ref Value2);
								FileSystem.Input(num, ref Value2);
								FileSystem.Input(num, ref Value2);
								FileSystem.Input(num, ref Value6);
								FileSystem.Input(num, ref Value2);
								FileSystem.Input(num, ref Value7);
								if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(Value6)))
								{
									Value6 = "NONE";
								}
								if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(Value7)) | (Strings.Len(RuntimeHelpers.GetObjectValue(Value7)) == 0))
								{
									Value7 = "NONE";
								}
								internalBase3.InternalType.RawValue = TranslateImportedInternalType(Conversions.ToString(Value6));
								internalBase4.InternalType.RawValue = Conversions.ToString(Value7);
								FileSystem.Input(num, ref Value2);
								FileSystem.Input(num, ref Value6);
								FileSystem.Input(num, ref Value2);
								FileSystem.Input(num, ref Value7);
								cDrawoffLiquid.NozzleDiameter.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
								cDrawoffGas.NozzleDiameter.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value7)));
								FileSystem.Input(num, ref Value2);
								FileSystem.Input(num, ref Value6);
								FileSystem.Input(num, ref Value2);
								FileSystem.Input(num, ref Value7);
								cDrawoffLiquid.LiquidDrawoffRate.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
								cDrawoffGas.GasDrawoffRate.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value7)));
								FileSystem.Input(num, ref Value2);
								FileSystem.Input(num, ref Value6);
								FileSystem.Input(num, ref Value2);
								FileSystem.Input(num, ref Value7);
								cDrawoffLiquid.LiquidDrawoffDensity.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6)));
								cDrawoffGas.GasDrawoffDensity.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value7)));
							}
							FileSystem.Input(num, ref Value2);
							break;
						}
						}
					}
					string Value14 = string.Empty;
					Collection collection = null;
					if (Operators.CompareString(Value2, "Column geometry", TextCompare: false) == 0)
					{
						FileSystem.Input(num, ref Value14);
						short Value15 = default(short);
						FileSystem.Input(num, ref Value15);
						short Value16 = default(short);
						FileSystem.Input(num, ref Value16);
						if (Operators.CompareString(Value14, "sketch_custom_posy_E", TextCompare: false) == 0)
						{
							short num9 = Value15;
							for (short num5 = 0; num5 <= num9; num5 = (short)unchecked(num5 + 1))
							{
								short num10 = Value16;
								for (short num11 = 0; num11 <= num10; num11 = (short)unchecked(num11 + 1))
								{
									FileSystem.Input(num, ref Value6);
									if (unchecked(num5 > 0 && num11 == 10))
									{
										cSection = (CSection)mdlSulcolGlobals.gProject.SectionController.sections[num5];
										cSection.SketchInfo.CustomPosY = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6))) * 1000.0;
									}
								}
							}
							FileSystem.Input(num, ref Value14);
							FileSystem.Input(num, ref Value15);
							FileSystem.Input(num, ref Value16);
						}
						if (Operators.CompareString(Value14, "sketch_custom_hgt_E", TextCompare: false) == 0)
						{
							short num12 = Value15;
							for (short num5 = 0; num5 <= num12; num5 = (short)unchecked(num5 + 1))
							{
								short num13 = Value16;
								for (short num11 = 0; num11 <= num13; num11 = (short)unchecked(num11 + 1))
								{
									FileSystem.Input(num, ref Value6);
									if (unchecked(num5 > 0 && num11 == 10))
									{
										cSection = (CSection)mdlSulcolGlobals.gProject.SectionController.sections[num5];
										cSection.SketchInfo.CustomHeight = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6))) * 1000.0;
									}
								}
							}
							FileSystem.Input(num, ref Value14);
							FileSystem.Input(num, ref Value16);
						}
						if (Operators.CompareString(Value14, "custom_manholes", TextCompare: false) == 0)
						{
							for (short num11 = 0; num11 < Value16; num11 = (short)(num11 + 1))
							{
								FileSystem.Input(num, ref Value6);
								FileSystem.Input(num, ref Value7);
								FileSystem.Input(num, ref Value8);
								mdlSulcolGlobals.gProject.Column.AddManholeDescription("M", Conversions.ToString(Value8), 0, Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value6))), Conversions.ToDouble(mdlSupport.LocalizeStringValue(Conversions.ToString(Value7))), aVisible: true);
							}
							if (!FileSystem.EOF(num))
							{
								collection = mdlSulcolGlobals.gProject.Column.GetAdditionalManholes();
								short num14 = (short)(Value16 - 1);
								for (short num11 = 0; num11 <= num14; num11 = (short)unchecked(num11 + 1))
								{
									FileSystem.Input(num, ref Value6);
									NewLateBinding.LateSetComplex(collection[num11 + 1], null, "Name", new object[1] { RuntimeHelpers.GetObjectValue(Value6) }, null, null, OptimisticSet: false, RValueBase: true);
								}
							}
						}
					}
					if (!FileSystem.EOF(num))
					{
						FileSystem.Input(num, ref Value2);
						if (Operators.CompareString(Value2, "custom_nozzle_names", TextCompare: false) == 0)
						{
							ReadCustomNozzleLabelArray(num, "manhole_name_f");
							ReadCustomNozzleLabelArray(num, "gas_feed_name_f");
							ReadCustomNozzleLabelArray(num, "gas_drawoff_name_f");
							ReadCustomNozzleLabelArray(num, "liq_drawoff_name_f");
							ReadCustomNozzleLabelArray(num, "liq_feed_col_name_f");
							ReadCustomNozzleLabelArray(num, "liq_feed_distr_name_f");
							FileSystem.Input(num, ref Value6);
							FileSystem.Input(num, ref Value7);
							if (mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntGasDrawoff, (short)(num3 + 1)) != null && Strings.Len(RuntimeHelpers.GetObjectValue(Value7)) != 0)
							{
								mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntGasDrawoff, (short)(num3 + 1)).Name = Conversions.ToString(Value7);
							}
							FileSystem.Input(num, ref Value6);
							FileSystem.Input(num, ref Value7);
							if (mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntLiquidDrawoff, 0) != null && Strings.Len(RuntimeHelpers.GetObjectValue(Value7)) != 0)
							{
								mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntLiquidDrawoff, 0).Name = Conversions.ToString(Value7);
							}
							ReadCustomNozzleLabelArray(num, "manhole_remark_f");
							ReadCustomNozzleLabelArray(num, "gas_feed_remark_f");
							ReadCustomNozzleLabelArray(num, "gas_drawoff_remark_f");
							ReadCustomNozzleLabelArray(num, "liq_drawoff_remark_f");
							ReadCustomNozzleLabelArray(num, "liq_feed_col_remark_f");
							ReadCustomNozzleLabelArray(num, "liq_feed_distr_remark_f");
							FileSystem.Input(num, ref Value6);
							FileSystem.Input(num, ref Value7);
							if (mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntGasDrawoff, (short)(num3 + 1)) != null && Strings.Len(RuntimeHelpers.GetObjectValue(Value7)) != 0)
							{
								mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntGasDrawoff, (short)(num3 + 1)).Remark = Conversions.ToString(Value7);
							}
							FileSystem.Input(num, ref Value6);
							FileSystem.Input(num, ref Value7);
							if (mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntLiquidDrawoff, 0) != null && Strings.Len(RuntimeHelpers.GetObjectValue(Value7)) != 0)
							{
								mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntLiquidDrawoff, 0).Remark = Conversions.ToString(Value7);
							}
						}
					}
					if (!FileSystem.EOF(num))
					{
						FileSystem.Input(num, ref Value6);
						mdlSulcolGlobals.gProject.Info.ServiceName = Conversions.ToString(Value6);
					}
				}
				finally
				{
					FileSystem.FileClose(num);
					FileSystem.Reset();
					FormAccess.FormColConfigurator().RefreshAll(refreshControls: true);
				}
			}
		}

		private void ReadCustomNozzleLabelArray(short fileNum, string arrayName)
		{
			string Value = string.Empty;
			string Value2 = string.Empty;
			FileSystem.Input(fileNum, ref Value);
			short Value3 = default(short);
			FileSystem.Input(fileNum, ref Value3);
			if (Operators.CompareString(Value, arrayName, TextCompare: false) != 0)
			{
				Interaction.MsgBox("CImporter: arrayNameInFile <> arrayName");
			}
			short num = Value3;
			checked
			{
				short Value4 = default(short);
				for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					FileSystem.Input(fileNum, ref Value4);
					FileSystem.Input(fileNum, ref Value2);
					switch (arrayName)
					{
					case "manhole_name_f":
						if (mdlSulcolGlobals.gProject.Column.GetManholeDescription(Value4) != null)
						{
							mdlSulcolGlobals.gProject.Column.GetManholeDescription(Value4).Name = Value2;
						}
						break;
					case "gas_feed_name_f":
						if (mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntGasFeed, Value4) != null)
						{
							mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntGasFeed, Value4).Name = Value2;
						}
						break;
					case "gas_drawoff_name_f":
						if (mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntGasDrawoff, Value4) != null)
						{
							mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntGasDrawoff, Value4).Name = Value2;
						}
						break;
					case "liq_drawoff_name_f":
						if (mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntLiquidDrawoff, Value4) != null)
						{
							mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntLiquidDrawoff, Value4).Name = Value2;
						}
						break;
					case "liq_feed_col_name_f":
						if (mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntCollectorLiquidFeed, Value4) != null)
						{
							mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntCollectorLiquidFeed, Value4).Name = Value2;
						}
						break;
					case "liq_feed_distr_name_f":
						if (mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntDistributorLiquidFeed, Value4) != null)
						{
							mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntDistributorLiquidFeed, Value4).Name = Value2;
						}
						break;
					case "manhole_remark_f":
						if (mdlSulcolGlobals.gProject.Column.GetManholeDescription(Value4) != null)
						{
							mdlSulcolGlobals.gProject.Column.GetManholeDescription(Value4).Remark = Value2;
						}
						break;
					case "gas_feed_remark_f":
						if (mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntGasFeed, Value4) != null)
						{
							mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntGasFeed, Value4).Remark = Value2;
						}
						break;
					case "gas_drawoff_remark_f":
						if (mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntGasDrawoff, Value4) != null)
						{
							mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntGasDrawoff, Value4).Remark = Value2;
						}
						break;
					case "liq_drawoff_remark_f":
						if (mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntLiquidDrawoff, Value4) != null)
						{
							mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntLiquidDrawoff, Value4).Remark = Value2;
						}
						break;
					case "liq_feed_col_remark_f":
						if (mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntCollectorLiquidFeed, Value4) != null)
						{
							mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntCollectorLiquidFeed, Value4).Remark = Value2;
						}
						break;
					case "liq_feed_distr_remark_f":
						if (mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntDistributorLiquidFeed, Value4) != null)
						{
							mdlSulcolGlobals.gProject.Column.GetNoozleDescription(mdlSketch.NozzleType.ntDistributorLiquidFeed, Value4).Remark = Value2;
						}
						break;
					}
				}
			}
		}

		private void ReadOneAndTrash(short aFileNumber)
		{
			object Value = null;
			FileSystem.Input(aFileNumber, ref Value);
		}

		private void ReadOne(short aFileNumber, CValue aValue)
		{
			object Value = null;
			FileSystem.Input(aFileNumber, ref Value);
			aValue.SI = Conversions.ToDouble(mdlSupport.LocalizeStringValue(Value.ToString()));
		}

		private string TranslateImportedInternalType(string aImportedType)
		{
			return Conversions.ToString(Interaction.IIf(string.IsNullOrEmpty(aImportedType), "NONE", aImportedType));
		}
	}
}
