using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MSXML2;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechBo;

namespace Sulzer.Sultech.SultechFramework
{
	public class CXmlSerializer
	{
		private DOMDocument mDomDocument;

		private IXMLDOMElement mCurrentObject;

		private string mXmlPath;

		private string mRevision;

		public string XmlPath
		{
			get
			{
				return mXmlPath;
			}
			set
			{
				mXmlPath = value;
			}
		}

		public string FileRevision => mRevision;

		public short FileVersion
		{
			get
			{
				short num = Conversions.ToShort(Strings.Replace(mRevision, ".", ""));
				checked
				{
					if (num < 1000)
					{
						if (num < 630)
						{
							num = (short)(num * 10);
						}
						else
						{
							short num2 = (short)Math.Round((double)num / 10.0);
							short num3 = (short)(num - num2 * 10);
							num = (short)(100 * num2 + num3);
						}
					}
					return num;
				}
			}
		}

		public void XMLSerializer_Open(ISerializable aObject)
		{
			string text = string.Empty;
			if (mCurrentObject == null)
			{
				text = Versioned.TypeName(aObject);
				mCurrentObject = (IXMLDOMElement)mDomDocument.nodeFromID(text);
			}
			if (mCurrentObject == null)
			{
				mCurrentObject = mDomDocument.createElement("object");
				mCurrentObject.setAttribute("name", text);
				mDomDocument.documentElement.appendChild(mCurrentObject);
			}
		}

		public void WriteField(string fieldName, object fieldValue)
		{
			if (fieldValue == null)
			{
				fieldValue = string.Empty;
			}
			string text = TranslateClrTypeToVb6(fieldValue.GetType().Name);
			if (mCurrentObject == null)
			{
				Interaction.MsgBox("XMLSerializer not open (2)!");
				return;
			}
			IXMLDOMElement iXMLDOMElement = mDomDocument.createElement("field");
			iXMLDOMElement.setAttribute("name", fieldName);
			iXMLDOMElement.setAttribute("type", text);
			switch (text)
			{
			case "String":
			case "Integer":
			case "Double":
			case "Long":
			case "Single":
			case "Currency":
			case "Byte":
			case "Decimal":
			case "Variant":
				iXMLDOMElement.setAttribute("value", Conversions.ToString(fieldValue));
				break;
			case "Date":
				iXMLDOMElement.setAttribute("value", Conversions.ToDate(fieldValue).ToString("yyyy-MM-dd hh:mm:ss"));
				break;
			case "Boolean":
				iXMLDOMElement.setAttribute("value", RuntimeHelpers.GetObjectValue(Interaction.IIf(Conversions.ToBoolean(fieldValue), 1, 0)));
				break;
			default:
				Interaction.MsgBox($"Field-Type {text} not Supported in CXMLSerializer.WriteField", MsgBoxStyle.OkOnly, "DEBUG");
				break;
			}
			AddOrReplaceNode(iXMLDOMElement);
			iXMLDOMElement = null;
		}

		private string TranslateClrTypeToVb6(string aCLRType)
		{
			string result = aCLRType;
			if (Operators.CompareString(aCLRType, "Int16", TextCompare: false) == 0)
			{
				result = "Integer";
			}
			if (Operators.CompareString(aCLRType, "Int32", TextCompare: false) == 0)
			{
				result = "Long";
			}
			if (Operators.CompareString(aCLRType, "eSectionType", TextCompare: false) == 0)
			{
				result = "Long";
			}
			if (Operators.CompareString(aCLRType, "UnitType", TextCompare: false) == 0)
			{
				result = "Long";
			}
			if (Operators.CompareString(aCLRType, "eColumnType", TextCompare: false) == 0)
			{
				result = "Long";
			}
			if (Operators.CompareString(aCLRType, "eMaterialMode", TextCompare: false) == 0)
			{
				result = "Long";
			}
			if (Operators.CompareString(aCLRType, "DateTime", TextCompare: false) == 0)
			{
				result = "Date";
			}
			return result;
		}

		public void WriteArray(string arrayName, object aArray)
		{
			WriteField(arrayName, RuntimeHelpers.GetObjectValue(aArray));
		}

		public void WriteSerializable(string aSerializableName, ISerializable aSerializable)
		{
			if (aSerializable != null)
			{
				IXMLDOMElement iXMLDOMElement = mDomDocument.createElement("serializable");
				iXMLDOMElement.setAttribute("name", aSerializableName);
				iXMLDOMElement.setAttribute("type", aSerializable.GetType().Name);
				AddOrReplaceNode(iXMLDOMElement);
				mCurrentObject = iXMLDOMElement;
				aSerializable.Serialize(this);
				mCurrentObject = (IXMLDOMElement)iXMLDOMElement.parentNode;
			}
		}

		public void WriteCollection(string aCollectionName, Collection aCollection)
		{
			IXMLDOMElement iXMLDOMElement = mDomDocument.createElement("collection");
			iXMLDOMElement.setAttribute("name", aCollectionName);
			if (aCollection.Count <= 0)
			{
				iXMLDOMElement.setAttribute("type", "Collection");
			}
			else
			{
				iXMLDOMElement.setAttribute("type", aCollection[1].GetType().Name);
			}
			AddOrReplaceNode(iXMLDOMElement);
			mCurrentObject = iXMLDOMElement;
			short num = 1;
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = aCollection.GetEnumerator();
				while (enumerator.MoveNext())
				{
					ISerializable serializable = (ISerializable)enumerator.Current;
					if (serializable is ISerializable)
					{
						WriteSerializable(aCollectionName + "_" + Conversions.ToString((int)num), serializable);
						num = checked((short)(num + 1));
					}
					else
					{
						Interaction.MsgBox("Die Colleciton beinhaltet nicht nur serializables!\r\n" + serializable.GetType().Name);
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
			mCurrentObject = (IXMLDOMElement)iXMLDOMElement.parentNode;
		}

		public void WriteDictionary(string aDictionaryName, Dictionary<string, object> aDictionary)
		{
			IXMLDOMElement iXMLDOMElement = mDomDocument.createElement("dictionary");
			iXMLDOMElement.setAttribute("name", aDictionaryName);
			Dictionary<string, object>.Enumerator enumerator = aDictionary.GetEnumerator();
			if (!enumerator.MoveNext())
			{
				iXMLDOMElement.setAttribute("type", "Dictionary");
			}
			else
			{
				iXMLDOMElement.setAttribute("type", enumerator.Current.Value.GetType().Name);
			}
			AddOrReplaceNode(iXMLDOMElement);
			mCurrentObject = iXMLDOMElement;
			short num = 1;
			checked
			{
				short num2 = (short)(aDictionary.Count - 1);
				for (num = 0; num <= num2; num = (short)unchecked(num + 1))
				{
					ISerializable serializable = (ISerializable)aDictionary[Conversions.ToString(unchecked((int)num))];
					if (serializable is ISerializable)
					{
						WriteSerializable(aDictionaryName + "_" + Conversions.ToString(num + 1), serializable);
					}
					else
					{
						Interaction.MsgBox("Der Dictionary beinhaltet nicht nur serializables!\r\n" + serializable.GetType().Name);
					}
				}
				mCurrentObject = (IXMLDOMElement)iXMLDOMElement.parentNode;
			}
		}

		public object ReadField(string fieldName, object aTargetArray = null)
		{
			object obj = null;
			if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(aTargetArray)) && !Information.IsArray(RuntimeHelpers.GetObjectValue(aTargetArray)))
			{
				Interaction.MsgBox("CXmlSerializer: ReadField(): aTargetArray is not an array!");
			}
			if (mCurrentObject != null && mCurrentObject.hasChildNodes())
			{
				IXMLDOMNodeList iXMLDOMNodeList = mCurrentObject.selectNodes("field");
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = iXMLDOMNodeList.GetEnumerator();
					while (enumerator.MoveNext())
					{
						IXMLDOMElement iXMLDOMElement = (IXMLDOMElement)enumerator.Current;
						if (!Operators.ConditionalCompareObjectEqual(iXMLDOMElement.getAttribute("name"), fieldName, TextCompare: false))
						{
							continue;
						}
						string text = Conversions.ToString(iXMLDOMElement.getAttribute("type"));
						string text2 = Conversions.ToString(iXMLDOMElement.getAttribute("value"));
						switch (text)
						{
						case "Integer":
							return Conversions.ToShort(text2);
						case "Double":
							text2 = ConvertValue(text2);
							return Conversions.ToDouble(text2);
						case "Long":
							text2 = ConvertValue(text2);
							return Conversions.ToInteger(text2);
						case "Boolean":
							if ((Operators.CompareString(text2, "Falsch", TextCompare: false) == 0) | (Operators.CompareString(text2, "False", TextCompare: false) == 0))
							{
								text2 = Conversions.ToString(0);
							}
							else if ((Operators.CompareString(text2, "Wahr", TextCompare: false) == 0) | (Operators.CompareString(text2, "True", TextCompare: false) == 0))
							{
								text2 = Conversions.ToString(1);
							}
							return RuntimeHelpers.GetObjectValue(Interaction.IIf(Conversions.ToDouble(text2) == 1.0, true, false));
						case "Single":
							text2 = ConvertValue(text2);
							return Conversions.ToSingle(text2);
						case "Currency":
							text2 = ConvertValue(text2);
							return Conversions.ToDecimal(text2);
						case "Byte":
							return Conversions.ToByte(text2);
						case "Date":
						{
							string s = text2;
							DateTime result = Conversions.ToDate(obj);
							bool num = DateTime.TryParse(s, out result);
							obj = result;
							if (!num)
							{
								DateTime dateTime = new DateTime(1900, 1, 1);
								return dateTime;
							}
							return obj;
						}
						case "Decimal":
							text2 = ConvertValue(text2);
							return Conversions.ToDecimal(text2);
						case "Variant":
							return ConvertValue(text2);
						case "String":
							return text2;
						default:
							if (Operators.CompareString(Strings.Mid(text, checked(Strings.Len(text) - 2)), "()", TextCompare: false) == 0)
							{
								if (aTargetArray != null)
								{
									ConvertStringToArray(text2, RuntimeHelpers.GetObjectValue(aTargetArray));
									return obj;
								}
								return null;
							}
							return null;
						}
					}
					return obj;
				}
				finally
				{
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
			}
			return obj;
		}

		private string ConvertValue(string aValue)
		{
			string text = string.Empty;
			string left = Strings.Mid(Strings.Format(1.1, "0.0"), 2, 1);
			if (Operators.CompareString(left, ".", TextCompare: false) == 0)
			{
				text = Strings.Replace(aValue, ",", ".");
			}
			else if (Operators.CompareString(left, ",", TextCompare: false) == 0)
			{
				text = Strings.Replace(aValue, ".", ",");
			}
			if (!mdlSupport.IsReallyNumeric(text))
			{
				text = "0";
			}
			return text;
		}

		public void ReadArray(string arrayName, object aTargetArray)
		{
			ReadField(arrayName, RuntimeHelpers.GetObjectValue(aTargetArray));
		}

		public void ReadSerializable(string aSerializableName, ISerializable aSerializable)
		{
			if (mCurrentObject == null || !mCurrentObject.hasChildNodes())
			{
				return;
			}
			IXMLDOMNodeList iXMLDOMNodeList = mCurrentObject.selectNodes("serializable");
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = iXMLDOMNodeList.GetEnumerator();
				while (enumerator.MoveNext())
				{
					IXMLDOMElement iXMLDOMElement = (IXMLDOMElement)enumerator.Current;
					if (Operators.ConditionalCompareObjectEqual(iXMLDOMElement.getAttribute("name"), aSerializableName, TextCompare: false))
					{
						if (Operators.CompareString(aSerializableName, "Sections_5", TextCompare: false) == 0)
						{
							iXMLDOMElement = iXMLDOMElement;
						}
						mCurrentObject = iXMLDOMElement;
						if (aSerializable is ISerializable)
						{
							aSerializable.Deserialize(this);
						}
						mCurrentObject = (IXMLDOMElement)iXMLDOMElement.parentNode;
						break;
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
		}

		public void ReadCollection(string aCollectionName, Collection aCollection)
		{
			//Discarded unreachable code: IL_04ba
			checked
			{
				short num = (short)aCollection.Count;
				for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					aCollection.Remove(1);
				}
				if (mCurrentObject == null || !mCurrentObject.hasChildNodes())
				{
					return;
				}
				IXMLDOMNodeList iXMLDOMNodeList = mCurrentObject.selectNodes("collection");
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = iXMLDOMNodeList.GetEnumerator();
					IEnumerator enumerator2 = default(IEnumerator);
					while (enumerator.MoveNext())
					{
						IXMLDOMElement iXMLDOMElement = (IXMLDOMElement)enumerator.Current;
						string left = Conversions.ToString(iXMLDOMElement.getAttribute("name"));
						if (Operators.CompareString(left, aCollectionName, TextCompare: false) != 0 || !iXMLDOMElement.hasChildNodes())
						{
							continue;
						}
						IXMLDOMNodeList iXMLDOMNodeList2 = iXMLDOMElement.selectNodes("serializable");
						short num3 = 1;
						try
						{
							enumerator2 = iXMLDOMNodeList2.GetEnumerator();
							while (enumerator2.MoveNext())
							{
								IXMLDOMElement iXMLDOMElement2 = (IXMLDOMElement)enumerator2.Current;
								string aSerializableName = Conversions.ToString(iXMLDOMElement2.getAttribute("name"));
								string text = Conversions.ToString(iXMLDOMElement2.getAttribute("type"));
								mCurrentObject = iXMLDOMElement;
								switch (text)
								{
								case "CSection":
								{
									CSection cSection = new CSection();
									ReadSerializable(aSerializableName, cSection);
									aCollection.Add(cSection, cSection.SectionId);
									break;
								}
								case "CDowncomer":
								{
									CDowncomer cDowncomer = new CDowncomer();
									ReadSerializable(aSerializableName, cDowncomer);
									aCollection.Add(cDowncomer, Conversions.ToString(aCollection.Count + 1));
									break;
								}
								case "CTrayDetailedResultElement":
								{
									CTrayDetailedResultElement cTrayDetailedResultElement = new CTrayDetailedResultElement();
									ReadSerializable(aSerializableName, cTrayDetailedResultElement);
									aCollection.Add(cTrayDetailedResultElement, cTrayDetailedResultElement.Identifier);
									break;
								}
								case "CTrayPanelResultElement":
								{
									CTrayPanelResultElement cTrayPanelResultElement = new CTrayPanelResultElement();
									ReadSerializable(aSerializableName, cTrayPanelResultElement);
									aCollection.Add(cTrayPanelResultElement, cTrayPanelResultElement.Identifier);
									break;
								}
								case "CFluidData":
								{
									CFluidData cFluidData = new CFluidData();
									ReadSerializable(aSerializableName, cFluidData);
									aCollection.Add(cFluidData, cFluidData.FluidId);
									break;
								}
								case "CFluidElement":
								{
									CFluidElement cFluidElement = new CFluidElement();
									ReadSerializable(aSerializableName, cFluidElement);
									aCollection.Add(cFluidElement, cFluidElement.id);
									break;
								}
								case "CPackingGeometry":
								{
									CPackingGeometry cPackingGeometry = new CPackingGeometry();
									ReadSerializable(aSerializableName, cPackingGeometry);
									aCollection.Add(cPackingGeometry, cPackingGeometry.GeometryId);
									break;
								}
								case "CTrayGeometry":
								{
									CTrayGeometry cTrayGeometry = new CTrayGeometry();
									ReadSerializable(aSerializableName, cTrayGeometry);
									aCollection.Add(cTrayGeometry, cTrayGeometry.GeometryId);
									break;
								}
								case "CInteger":
								{
									CInteger cInteger = new CInteger();
									ReadSerializable(aSerializableName, cInteger);
									aCollection.Add(cInteger, cInteger.Key);
									break;
								}
								case "CPumparound":
								{
									CPumparound cPumparound = new CPumparound();
									ReadSerializable(aSerializableName, cPumparound);
									aCollection.Add(cPumparound, cPumparound.Id);
									break;
								}
								case "CPumparoundResult":
								{
									CPumparoundResult cPumparoundResult = new CPumparoundResult();
									ReadSerializable(aSerializableName, cPumparoundResult);
									aCollection.Add(cPumparoundResult, cPumparoundResult.Id);
									break;
								}
								case "CManhole":
								{
									CManhole cManhole = new CManhole();
									IColumnElement item = cManhole;
									ReadSerializable(aSerializableName, cManhole);
									aCollection.Add(item, cManhole.Id);
									break;
								}
								case "CNozzle":
								{
									CNozzle cNozzle = new CNozzle();
									IColumnElement item = cNozzle;
									ReadSerializable(aSerializableName, cNozzle);
									aCollection.Add(item, cNozzle.Id);
									break;
								}
								case "CFlange":
								{
									CFlange cFlange = new CFlange();
									IColumnElement item = cFlange;
									ReadSerializable(aSerializableName, cFlange);
									aCollection.Add(item, cFlange.Id);
									break;
								}
								case "CTraySpacing":
								{
									CTraySpacing cTraySpacing = new CTraySpacing();
									ReadSerializable(aSerializableName, cTraySpacing);
									aCollection.Add(cTraySpacing, cTraySpacing.id);
									break;
								}
								case "CTrayCase":
								{
									CTrayCase cTrayCase = new CTrayCase();
									ReadSerializable(aSerializableName, cTrayCase);
									aCollection.Add(cTrayCase, cTrayCase.id);
									break;
								}
								default:
									Interaction.MsgBox("Kann Typ " + text + " nicht deserialisieren.");
									break;
								}
								mCurrentObject = (IXMLDOMElement)iXMLDOMElement.parentNode;
								num3 = (short)(num3 + 1);
							}
							break;
						}
						finally
						{
							if (enumerator2 is IDisposable)
							{
								(enumerator2 as IDisposable).Dispose();
							}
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
			}
		}

		public void ReadDictionary(string aDictionaryName, Dictionary<string, object> aDictionary)
		{
			//Discarded unreachable code: IL_04f0
			aDictionary.Clear();
			if (mCurrentObject == null || !mCurrentObject.hasChildNodes())
			{
				return;
			}
			IXMLDOMNodeList iXMLDOMNodeList = mCurrentObject.selectNodes("dictionary");
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = iXMLDOMNodeList.GetEnumerator();
				IEnumerator enumerator2 = default(IEnumerator);
				while (enumerator.MoveNext())
				{
					IXMLDOMElement iXMLDOMElement = (IXMLDOMElement)enumerator.Current;
					string left = Conversions.ToString(iXMLDOMElement.getAttribute("name"));
					if (Operators.CompareString(left, aDictionaryName, TextCompare: false) != 0 || !iXMLDOMElement.hasChildNodes())
					{
						continue;
					}
					IXMLDOMNodeList iXMLDOMNodeList2 = iXMLDOMElement.selectNodes("serializable");
					try
					{
						enumerator2 = iXMLDOMNodeList2.GetEnumerator();
						while (enumerator2.MoveNext())
						{
							IXMLDOMElement iXMLDOMElement2 = (IXMLDOMElement)enumerator2.Current;
							string text = Conversions.ToString(iXMLDOMElement2.getAttribute("name"));
							string text2 = Conversions.ToString(iXMLDOMElement2.getAttribute("type"));
							mCurrentObject = iXMLDOMElement;
							switch (text2)
							{
							case "CSection":
							{
								CSection cSection = new CSection();
								ReadSerializable(text, cSection);
								aDictionary.Add(text, cSection);
								break;
							}
							case "CDowncomer":
							{
								CDowncomer cDowncomer = new CDowncomer();
								ReadSerializable(text, cDowncomer);
								aDictionary.Add(text, cDowncomer);
								break;
							}
							case "CTrayDetailedResultElement":
							{
								CTrayDetailedResultElement cTrayDetailedResultElement = new CTrayDetailedResultElement();
								ReadSerializable(text, cTrayDetailedResultElement);
								aDictionary.Add(text, cTrayDetailedResultElement);
								break;
							}
							case "CTrayPanelResultElement":
							{
								CTrayPanelResultElement cTrayPanelResultElement = new CTrayPanelResultElement();
								ReadSerializable(text, cTrayPanelResultElement);
								aDictionary.Add(text, cTrayPanelResultElement);
								break;
							}
							case "CFluidData":
							{
								CFluidData cFluidData = new CFluidData();
								ReadSerializable(text, cFluidData);
								aDictionary.Add(text, cFluidData);
								break;
							}
							case "CPackingGeometry":
							{
								CPackingGeometry cPackingGeometry = new CPackingGeometry();
								ReadSerializable(text, cPackingGeometry);
								aDictionary.Add(text, cPackingGeometry);
								break;
							}
							case "CTrayGeometry":
							{
								CTrayGeometry cTrayGeometry = new CTrayGeometry();
								ReadSerializable(text, cTrayGeometry);
								aDictionary.Add(text, cTrayGeometry);
								break;
							}
							case "CInteger":
							{
								CInteger cInteger = new CInteger();
								ReadSerializable(text, cInteger);
								aDictionary.Add(text, cInteger);
								break;
							}
							case "CDistributor":
							{
								CDistributor cDistributor = new CDistributor();
								ReadSerializable(text, cDistributor);
								InternalBase value = cDistributor;
								aDictionary.Add(Conversions.ToString(0), value);
								break;
							}
							case "CCollector":
							{
								CCollector cCollector = new CCollector();
								ReadSerializable(text, cCollector);
								InternalBase value = cCollector;
								aDictionary.Add(Conversions.ToString(1), value);
								break;
							}
							case "CSupport":
							{
								CSupport cSupport = new CSupport();
								ReadSerializable(text, cSupport);
								InternalBase value = cSupport;
								aDictionary.Add(Conversions.ToString(2), value);
								break;
							}
							case "CDistributorResult":
							{
								CDistributorResult cDistributorResult = new CDistributorResult();
								ReadSerializable(text, cDistributorResult);
								aDictionary.Add(Conversions.ToString(0), cDistributorResult);
								break;
							}
							case "CCollectorResult":
							{
								CCollectorResult cCollectorResult = new CCollectorResult();
								ReadSerializable(text, cCollectorResult);
								aDictionary.Add(Conversions.ToString(1), cCollectorResult);
								break;
							}
							case "CSupportResult":
							{
								CSupportResult cSupportResult = new CSupportResult();
								ReadSerializable(text, cSupportResult);
								aDictionary.Add(Conversions.ToString(2), cSupportResult);
								break;
							}
							case "CManhole":
							{
								CManhole cManhole = new CManhole();
								ReadSerializable(text, cManhole);
								InternalBase value = cManhole;
								aDictionary.Add(Conversions.ToString(3), value);
								break;
							}
							case "CFeedGas":
							{
								CFeedGas cFeedGas = new CFeedGas();
								ReadSerializable(text, cFeedGas);
								InternalBase value = cFeedGas;
								aDictionary.Add(Conversions.ToString(4), value);
								break;
							}
							case "CFeedLiquid":
							{
								CFeedLiquid cFeedLiquid = new CFeedLiquid();
								ReadSerializable(text, cFeedLiquid);
								InternalBase value = cFeedLiquid;
								aDictionary.Add(Conversions.ToString(5), value);
								break;
							}
							case "CDrawoffLiquid":
							{
								CDrawoffLiquid cDrawoffLiquid = new CDrawoffLiquid();
								ReadSerializable(text, cDrawoffLiquid);
								InternalBase value = cDrawoffLiquid;
								aDictionary.Add(Conversions.ToString(7), value);
								break;
							}
							case "CDrawoffGas":
							{
								CDrawoffGas cDrawoffGas = new CDrawoffGas();
								ReadSerializable(text, cDrawoffGas);
								InternalBase value = cDrawoffGas;
								aDictionary.Add(Conversions.ToString(6), value);
								break;
							}
							default:
								Interaction.MsgBox("Kann Typ " + text2 + " nicht deserialisieren.");
								break;
							}
							mCurrentObject = (IXMLDOMElement)iXMLDOMElement.parentNode;
						}
						break;
					}
					finally
					{
						if (enumerator2 is IDisposable)
						{
							(enumerator2 as IDisposable).Dispose();
						}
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
		}

		public void Save()
		{
			mDomDocument.validate();
			if (Strings.Len(mDomDocument.parseError.reason) != 0)
			{
				Interaction.MsgBox("ERROR: " + mDomDocument.parseError.reason);
			}
			else
			{
				mDomDocument.save(mXmlPath);
			}
		}

		public void InitForClone()
		{
			mDomDocument = new DOMDocumentClass();
			DOMDocument dOMDocument = mDomDocument;
			dOMDocument.resolveExternals = false;
			dOMDocument.validateOnParse = false;
			dOMDocument.async = false;
			dOMDocument.loadXML("<objects></objects>");
			if (Strings.Len(dOMDocument.parseError.reason) != 0)
			{
				int errorCode = dOMDocument.parseError.errorCode;
				Interaction.MsgBox("ERROR: " + Conversions.ToString(dOMDocument.parseError.errorCode) + ": " + dOMDocument.parseError.reason);
			}
			dOMDocument = null;
		}

		public string GetXml()
		{
			return mDomDocument.xml;
		}

		public bool Init(string aXmlPath, bool aNewFile = false)
		{
			bool result = true;
			mXmlPath = aXmlPath;
			if (aNewFile & File.Exists(mXmlPath))
			{
				File.Delete(mXmlPath);
			}
			if (!File.Exists(mXmlPath))
			{
				StreamWriter streamWriter = File.CreateText(mXmlPath);
				StreamWriter streamWriter2 = streamWriter;
				streamWriter2.WriteLine("<?xml version=\"1.0\"?>");
				streamWriter2.WriteLine("<!DOCTYPE objects [");
				streamWriter2.WriteLine("<!ELEMENT objects ( object* ) >");
				streamWriter2.WriteLine("<!ELEMENT object ( field | serializable )* >");
				streamWriter2.WriteLine("<!ATTLIST object name ID #REQUIRED>");
				streamWriter2.WriteLine("<!ELEMENT field EMPTY >");
				streamWriter2.WriteLine("<!ATTLIST field");
				streamWriter2.WriteLine("name CDATA #REQUIRED");
				streamWriter2.WriteLine("type CDATA #REQUIRED");
				streamWriter2.WriteLine("value CDATA #REQUIRED");
				streamWriter2.WriteLine(">");
				streamWriter2.WriteLine("<!ELEMENT serializable ( field | serializable | collection | dictionary )* >");
				streamWriter2.WriteLine("<!ATTLIST serializable");
				streamWriter2.WriteLine("name CDATA #REQUIRED");
				streamWriter2.WriteLine("type CDATA #REQUIRED");
				streamWriter2.WriteLine(">");
				streamWriter2.WriteLine("<!ELEMENT array ( arrayelement* ) >");
				streamWriter2.WriteLine("<!ATTLIST array");
				streamWriter2.WriteLine("name CDATA #REQUIRED");
				streamWriter2.WriteLine("type CDATA #REQUIRED");
				streamWriter2.WriteLine("ubound CDATA #REQUIRED");
				streamWriter2.WriteLine(">");
				streamWriter2.WriteLine("<!ELEMENT arrayelement ( serializable* ) >");
				streamWriter2.WriteLine("<!ATTLIST arrayelement");
				streamWriter2.WriteLine("name CDATA #REQUIRED");
				streamWriter2.WriteLine("index CDATA #REQUIRED");
				streamWriter2.WriteLine(">");
				streamWriter2.WriteLine("<!ELEMENT collection ( serializable* ) >");
				streamWriter2.WriteLine("<!ATTLIST collection");
				streamWriter2.WriteLine("name CDATA #REQUIRED");
				streamWriter2.WriteLine("type CDATA #REQUIRED");
				streamWriter2.WriteLine(">");
				streamWriter2.WriteLine("<!ELEMENT dictionary ( serializable* ) >");
				streamWriter2.WriteLine("<!ATTLIST dictionary");
				streamWriter2.WriteLine("name CDATA #REQUIRED");
				streamWriter2.WriteLine("type CDATA #REQUIRED");
				streamWriter2.WriteLine(">");
				streamWriter2.WriteLine("]>");
				streamWriter2.WriteLine("<objects></objects>");
				streamWriter2.Close();
				streamWriter2.Dispose();
				streamWriter2 = null;
			}
			mDomDocument = new DOMDocumentClass();
			SetApplicationRevision();
			DOMDocument dOMDocument = mDomDocument;
			dOMDocument.resolveExternals = true;
			dOMDocument.validateOnParse = true;
			dOMDocument.async = false;
			dOMDocument.load(mXmlPath);
			if (Strings.Len(dOMDocument.parseError.reason) != 0)
			{
				int errorCode = dOMDocument.parseError.errorCode;
				result = false;
			}
			dOMDocument = null;
			return result;
		}

		private void SetApplicationRevision()
		{
			CSultechXMLFile cSultechXMLFile = new CSultechXMLFile();
			cSultechXMLFile.OpenFile(mXmlPath);
			try
			{
				mRevision = cSultechXMLFile.GetProjectInfo("ApplicationRevision");
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				mRevision = mdlGLOBAL.APPLICATION_VERSION_LONG;
				ProjectData.ClearProjectError();
			}
			cSultechXMLFile.CloseFile();
			cSultechXMLFile = null;
		}

		private void Class_Finalize()
		{
			mCurrentObject = null;
			mDomDocument = null;
		}

		protected override void Finalize()
		{
			Class_Finalize();
			base.Finalize();
		}

		private string ConvertArrayToString(object aFromArray)
		{
			checked
			{
				string[] array = new string[Information.UBound((Array)aFromArray) + 1];
				short num = (short)Information.UBound((Array)aFromArray);
				for (short num2 = 1; num2 <= num; num2 = (short)unchecked(num2 + 1))
				{
					array[num2] = Conversions.ToString(NewLateBinding.LateIndexGet(aFromArray, new object[1] { num2 }, null));
				}
				return Strings.Join(array, ";");
			}
		}

		private void ConvertStringToArray(string aString, object aTargetArray)
		{
			string[] array = Strings.Split(aString, ";");
			checked
			{
				switch (Versioned.TypeName(RuntimeHelpers.GetObjectValue(aTargetArray)))
				{
				case "Integer()":
				{
					short num7 = (short)Information.UBound(array);
					for (short num2 = 0; num2 <= num7; num2 = (short)unchecked(num2 + 1))
					{
						NewLateBinding.LateIndexSet(aTargetArray, new object[2]
						{
							num2,
							short.Parse(array[num2])
						}, null);
					}
					break;
				}
				case "Double()":
				{
					short num11 = (short)Information.UBound(array);
					for (short num2 = 0; num2 <= num11; num2 = (short)unchecked(num2 + 1))
					{
						NewLateBinding.LateIndexSet(aTargetArray, new object[2]
						{
							num2,
							double.Parse(array[num2])
						}, null);
					}
					break;
				}
				case "Long()":
				{
					short num3 = (short)Information.UBound(array);
					for (short num2 = 0; num2 <= num3; num2 = (short)unchecked(num2 + 1))
					{
						NewLateBinding.LateIndexSet(aTargetArray, new object[2]
						{
							num2,
							int.Parse(array[num2])
						}, null);
					}
					break;
				}
				case "Boolean()":
				{
					short num9 = (short)Information.UBound(array);
					for (short num2 = 0; num2 <= num9; num2 = (short)unchecked(num2 + 1))
					{
						NewLateBinding.LateIndexSet(aTargetArray, new object[2]
						{
							num2,
							Conversions.ToBoolean(array[num2])
						}, null);
					}
					break;
				}
				case "Single()":
				{
					short num5 = (short)Information.UBound(array);
					for (short num2 = 0; num2 <= num5; num2 = (short)unchecked(num2 + 1))
					{
						NewLateBinding.LateIndexSet(aTargetArray, new object[2]
						{
							num2,
							float.Parse(array[num2])
						}, null);
					}
					break;
				}
				case "Currency()":
				{
					short num12 = (short)Information.UBound(array);
					for (short num2 = 0; num2 <= num12; num2 = (short)unchecked(num2 + 1))
					{
						NewLateBinding.LateIndexSet(aTargetArray, new object[2]
						{
							num2,
							decimal.Parse(array[num2])
						}, null);
					}
					break;
				}
				case "Byte()":
				{
					short num10 = (short)Information.UBound(array);
					for (short num2 = 0; num2 <= num10; num2 = (short)unchecked(num2 + 1))
					{
						NewLateBinding.LateIndexSet(aTargetArray, new object[2]
						{
							num2,
							byte.Parse(array[num2])
						}, null);
					}
					break;
				}
				case "Date()":
				{
					short num8 = (short)Information.UBound(array);
					for (short num2 = 0; num2 <= num8; num2 = (short)unchecked(num2 + 1))
					{
						NewLateBinding.LateIndexSet(aTargetArray, new object[2]
						{
							num2,
							DateTime.Parse(array[num2])
						}, null);
					}
					break;
				}
				case "Decimal()":
				{
					short num6 = (short)Information.UBound(array);
					for (short num2 = 0; num2 <= num6; num2 = (short)unchecked(num2 + 1))
					{
						NewLateBinding.LateIndexSet(aTargetArray, new object[2]
						{
							num2,
							decimal.Parse(array[num2])
						}, null);
					}
					break;
				}
				case "Object()":
				{
					short num4 = (short)Information.UBound(array);
					for (short num2 = 0; num2 <= num4; num2 = (short)unchecked(num2 + 1))
					{
						NewLateBinding.LateIndexSet(aTargetArray, new object[2]
						{
							num2,
							array[num2]
						}, null);
					}
					break;
				}
				case "String()":
				{
					short num = (short)Information.UBound(array);
					for (short num2 = 0; num2 <= num; num2 = (short)unchecked(num2 + 1))
					{
						NewLateBinding.LateIndexSet(aTargetArray, new object[2]
						{
							num2,
							array[num2]
						}, null);
					}
					break;
				}
				default:
					Interaction.MsgBox($"Array-Type {Versioned.TypeName(RuntimeHelpers.GetObjectValue(aTargetArray))} not supported in CXMLSerializer.ConvertStringToArray", MsgBoxStyle.OkOnly, "DEBUG");
					break;
				}
			}
		}

		private void AddOrReplaceNode(IXMLDOMElement aNewNode)
		{
			IXMLDOMElement iXMLDOMElement = null;
			IXMLDOMElement iXMLDOMElement2 = null;
			IXMLDOMNodeList iXMLDOMNodeList = null;
			string empty = string.Empty;
			if (mCurrentObject.hasChildNodes())
			{
				iXMLDOMNodeList = mCurrentObject.selectNodes(aNewNode.baseName);
				empty = Conversions.ToString(aNewNode.getAttribute("name"));
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = iXMLDOMNodeList.GetEnumerator();
					while (enumerator.MoveNext())
					{
						iXMLDOMElement2 = (IXMLDOMElement)enumerator.Current;
						if (Operators.ConditionalCompareObjectEqual(iXMLDOMElement2.getAttribute("name"), empty, TextCompare: false))
						{
							iXMLDOMElement = iXMLDOMElement2;
							break;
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
			}
			if (iXMLDOMElement == null)
			{
				mCurrentObject.appendChild(aNewNode);
			}
			else
			{
				mCurrentObject.replaceChild(aNewNode, iXMLDOMElement);
			}
		}
	}
}
