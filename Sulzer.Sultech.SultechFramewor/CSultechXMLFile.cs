using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MSXML2;

namespace Sulzer.Sultech.SultechFramework
{
	public class CSultechXMLFile
	{
		private DOMDocument mDomDocument;

		private IXMLDOMElement mCurrentObject;

		public CSultechXMLFile()
		{
			mDomDocument = new DOMDocumentClass();
		}

		public bool OpenFile(string aFileName)
		{
			mDomDocument.load(aFileName);
			return Init();
		}

		public string GetProjectInfo(string aInfoDescription)
		{
			Init();
			return ReadValue("serializable", "", "", "Info", aInfoDescription).ToString();
		}

		private bool Init()
		{
			try
			{
				mCurrentObject = (IXMLDOMElement)mDomDocument.getElementsByTagName("objects")[0];
			}
			finally
			{
			}
			return mCurrentObject != null;
		}

		private object ReadValue(string aTagName, string aRootName, string aTagName2, string aValueName, string aFieldName)
		{
			IXMLDOMNodeList elementsByTagName = mCurrentObject.getElementsByTagName(aTagName);
			IEnumerator enumerator = default(IEnumerator);
			IXMLDOMElement iXMLDOMElement;
			IXMLDOMNodeList elementsByTagName2;
			IXMLDOMElement iXMLDOMElement2;
			try
			{
				enumerator = elementsByTagName.GetEnumerator();
				IEnumerator enumerator2 = default(IEnumerator);
				while (enumerator.MoveNext())
				{
					iXMLDOMElement = (IXMLDOMElement)enumerator.Current;
					if (Operators.CompareString(aRootName, "", TextCompare: false) == 0)
					{
						if (Operators.ConditionalCompareObjectEqual(iXMLDOMElement.getAttribute("name"), aValueName, TextCompare: false))
						{
							mCurrentObject = iXMLDOMElement;
							break;
						}
					}
					else
					{
						if (!Operators.ConditionalCompareObjectEqual(iXMLDOMElement.getAttribute("name"), aRootName, TextCompare: false))
						{
							continue;
						}
						if (Operators.CompareString(aValueName, "", TextCompare: false) != 0)
						{
							elementsByTagName2 = iXMLDOMElement.getElementsByTagName(aTagName2);
							try
							{
								enumerator2 = elementsByTagName2.GetEnumerator();
								while (enumerator2.MoveNext())
								{
									iXMLDOMElement2 = (IXMLDOMElement)enumerator2.Current;
									if (Operators.ConditionalCompareObjectEqual(iXMLDOMElement2.getAttribute("name"), aValueName, TextCompare: false))
									{
										mCurrentObject = iXMLDOMElement2;
										break;
									}
								}
							}
							finally
							{
								if (enumerator2 is IDisposable)
								{
									(enumerator2 as IDisposable).Dispose();
								}
							}
						}
						else
						{
							mCurrentObject = iXMLDOMElement;
						}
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
			object obj;
			if (Operators.CompareString(mCurrentObject.getAttribute("type").ToString(), "CValue", TextCompare: false) == 0)
			{
				double num = Conversions.ToDouble(ReadField("ConversionFactorToSI"));
				obj = Operators.MultiplyObject(ReadField(aFieldName), num);
			}
			else
			{
				obj = RuntimeHelpers.GetObjectValue(ReadField(aFieldName));
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			elementsByTagName = null;
			iXMLDOMElement = null;
			elementsByTagName2 = null;
			iXMLDOMElement2 = null;
			return obj;
		}

		private object ReadField(string fieldName, object aTargetArray = null)
		{
			object result = null;
			if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(aTargetArray)) && !Information.IsArray(RuntimeHelpers.GetObjectValue(aTargetArray)))
			{
				Interaction.MsgBox("ReadField(): aTargetArray is not an array!", MsgBoxStyle.Critical, "CSultechXMLFile");
			}
			IXMLDOMElement iXMLDOMElement;
			IXMLDOMNodeList iXMLDOMNodeList;
			if (mCurrentObject != null && mCurrentObject.hasChildNodes())
			{
				iXMLDOMNodeList = mCurrentObject.selectNodes("field");
				IEnumerator enumerator = default(IEnumerator);
				try
				{
					enumerator = iXMLDOMNodeList.GetEnumerator();
					while (enumerator.MoveNext())
					{
						iXMLDOMElement = (IXMLDOMElement)enumerator.Current;
						if (!Operators.ConditionalCompareObjectEqual(iXMLDOMElement.getAttribute("name"), fieldName, TextCompare: false))
						{
							continue;
						}
						string text = Conversions.ToString(iXMLDOMElement.getAttribute("type"));
						string text2 = Conversions.ToString(iXMLDOMElement.getAttribute("value"));
						switch (text)
						{
						case "Integer":
							result = Conversions.ToShort(text2);
							break;
						case "Double":
							result = Conversions.ToDouble(text2);
							break;
						case "Long":
							result = Conversions.ToInteger(text2);
							break;
						case "Boolean":
							if ((Operators.CompareString(text2, "Falsch", TextCompare: false) == 0) | (Operators.CompareString(text2, "False", TextCompare: false) == 0))
							{
								text2 = Conversions.ToString(0);
							}
							else if ((Operators.CompareString(text2, "Wahr", TextCompare: false) == 0) | (Operators.CompareString(text2, "True", TextCompare: false) == 0))
							{
								text2 = Conversions.ToString(1);
							}
							result = RuntimeHelpers.GetObjectValue(Interaction.IIf(Conversions.ToDouble(text2) == 1.0, true, false));
							break;
						case "Single":
							result = Conversions.ToSingle(text2);
							break;
						case "Currency":
							result = Conversions.ToDecimal(text2);
							break;
						case "Byte":
							result = Conversions.ToByte(text2);
							break;
						case "Date":
							result = Conversions.ToDate(text2);
							break;
						case "Decimal":
							result = Conversions.ToDecimal(text2);
							break;
						case "Variant":
							result = text2;
							break;
						case "String":
							result = text2;
							break;
						}
						break;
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
			iXMLDOMElement = null;
			iXMLDOMNodeList = null;
			return result;
		}

		public void CloseFile()
		{
			mDomDocument = null;
		}
	}
}
