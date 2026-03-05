using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Controls;

namespace Sulzer.Sultech.SultechFramework
{
	public class CValueHandler
	{
		private const short SS_CELL_TYPE_STATIC_TEXT = 5;

		public void SetCellValue(GridViewAsFPSpread aGridCtl, short aColumn, short aRow, CValue aValue, bool isCalculated = false)
		{
			aGridCtl.WrapperCol = aColumn;
			aGridCtl.WrapperRow = aRow;
			SetInputOnGrid(aValue, aGridCtl, null, isCalculated);
		}

		public void SetInput(CValue aValue, Control aInputField, Label aLabel, bool isCalculated = false)
		{
			if (aLabel != null)
			{
				aLabel.Text = aValue.Label;
			}
			if (aInputField != null)
			{
				aInputField.Text = aValue.ValueAsString;
				if (!ValidateInput(aValue, aInputField))
				{
					aInputField.ForeColor = Color.Red;
					aInputField.Font = mdlSupport.ChangeFontstyleBold(aInputField.Font, aSetBold: true);
				}
				else
				{
					aInputField.ForeColor = SystemColors.WindowText;
					aInputField.Font = mdlSupport.ChangeFontstyleBold(aInputField.Font, aSetBold: false);
				}
				if (isCalculated)
				{
					aInputField.BackColor = Color.FromArgb(255, 255, 192);
				}
				else
				{
					aInputField.BackColor = SystemColors.Window;
				}
			}
		}

		public void SetInputOnGrid(CValue aValue, GridViewAsFPSpread aGrid, Label aLabel, bool isCalculated = false)
		{
			if (aLabel != null)
			{
				aLabel.Text = aValue.Label;
			}
			if (aGrid == null)
			{
				return;
			}
			if (aValue == null)
			{
				aGrid.Text = "-";
				aGrid.WrapperCellForeColor = SystemColors.WindowText;
				aGrid.WrapperCellBackColor = SystemColors.Window;
				aGrid.WrapperFontBold(bold: false);
				return;
			}
			aGrid.Text = aValue.ValueAsString;
			if (!ValidateInput(aValue, aGrid))
			{
				aGrid.WrapperCellForeColor = Color.Red;
				aGrid.WrapperFontBold(bold: true);
			}
			else
			{
				aGrid.WrapperCellForeColor = SystemColors.WindowText;
				aGrid.WrapperFontBold(bold: false);
			}
			if (isCalculated)
			{
				aGrid.WrapperCellBackColor = Color.FromArgb(255, 255, 192);
			}
			else
			{
				aGrid.WrapperCellBackColor = SystemColors.Window;
			}
		}

		public bool ValidateInput(CValue aValue, Control aInputField, bool bMarkAndFocus = false)
		{
			bool flag = true;
			if (!(Information.IsDBNull(aValue) | (Operators.CompareString(Strings.UCase(aInputField.Text), "N/A", TextCompare: false) == 0)))
			{
				double aValueToCheck = mdlSupport.LocalizedStringValueToDouble(aInputField.Text);
				flag = aValue.InRange(aValueToCheck);
				string aMessageText = aValue.ToolTipInformation + ": Input Error: Out of Bounds\r\nPlease Input a Value Between: \r\n" + aValue.MinMaxToolTipInformation;
				if (!flag && bMarkAndFocus)
				{
					modErrorHandling.AlertBox(modErrorHandling.TMessageClass.USER_WARNING, aMessageText);
					mdlSupport.MarkAndFocus(aInputField);
				}
			}
			return flag;
		}
	}
}
