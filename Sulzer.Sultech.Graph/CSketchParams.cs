using System;
using System.Collections;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechBo;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.Graph
{
	public class CSketchParams : ISerializable
	{
		public enum eColumnType
		{
			ctNone,
			ctFlansch,
			ctManhole
		}

		public bool kopf_visible;

		public bool sumpf_visible;

		public bool type_colf;

		public double scx;

		public double scy;

		public double mmx;

		public double mmy;

		public double scy_scale;

		public double scx_scale;

		public bool inlet_visible;

		public double strtx;

		public double strty;

		public string direc_object;

		public short maxLNr_L;

		public short maxLNr_G;

		public short maxLNr_mannl_sec;

		public short pa_totalview_flag;

		public double pack_label_offset;

		public eColumnType ForcedColumnType;

		public CBoolValue nozzletab;

		public CBoolValue select_meas;

		public CBoolValue meas_intern;

		public CBoolValue descr_intern;

		public CBoolValue select_descr;

		public CBoolValue pessimistic_design;

		public CBoolValue offsetpacking;

		public CBoolValue reverseTrayNumbers;

		public void Init()
		{
			if (scy_scale == 0.0)
			{
				strty = 0.0;
				scy_scale = 1.23;
			}
			if (scx_scale == 0.0)
			{
				strtx = 0.0;
				scx_scale = 0.7;
				if (scx_scale * mdlSulcolGlobals.gProject.Column.GetMaxDiameter() > 11.0)
				{
					scx_scale = 11.0 / mdlSulcolGlobals.gProject.Column.GetMaxDiameter();
					scy_scale = 1.0 / scx_scale;
				}
			}
			if (offsetpacking.RawValue)
			{
				pack_label_offset = 30.0;
			}
			else
			{
				pack_label_offset = 15.0;
			}
			type_colf = ColumnHasManholes();
			pa_totalview_flag = -1;
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mdlSulcolGlobals.gProject.SectionController.sections.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CSection cSection = (CSection)enumerator.Current;
					if (!cSection.TotalView)
					{
						pa_totalview_flag = 0;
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

		public bool ColumnHasManholes()
		{
			if (mdlSulcolGlobals.gProject.Column.HasVSTDistributor())
			{
				return false;
			}
			switch (ForcedColumnType)
			{
			case eColumnType.ctFlansch:
				return false;
			case eColumnType.ctManhole:
				return true;
			default:
				if (mdlSulcolGlobals.gProject.Column.GetMaxDiameter() > 0.80000000001)
				{
					return true;
				}
				return false;
			}
		}

		public void CalculateScaleAndDefaults()
		{
			CColumn column = mdlSulcolGlobals.gProject.Column;
			if (!((scy != 0.0) | (scx != 0.0)))
			{
				double columnHeight = column.GetColumnHeight();
				double maxDiameter = column.GetMaxDiameter();
				scy = scy_scale * columnHeight;
				scx = scx_scale * scy;
				strtx = scx * (0.23 + maxDiameter / scy * 2.0 / 3.0);
				strty = 0.073 * scy + column.SketchElements.Sump.Height;
				mmy = scy / 300.0;
				mmx = scx / 210.0;
				column = null;
			}
		}

		private void ClassInitialize()
		{
			if (string.IsNullOrEmpty(direc_object))
			{
				direc_object = "pictout";
			}
			kopf_visible = true;
			sumpf_visible = true;
			inlet_visible = true;
			select_meas.RawValue = true;
			pa_totalview_flag = -1;
			select_descr.RawValue = true;
			meas_intern.RawValue = true;
			descr_intern.RawValue = true;
			pessimistic_design.RawValue = true;
			nozzletab.RawValue = true;
		}

		public CSketchParams()
		{
			nozzletab = new CBoolValue();
			select_meas = new CBoolValue();
			meas_intern = new CBoolValue();
			descr_intern = new CBoolValue();
			select_descr = new CBoolValue();
			pessimistic_design = new CBoolValue();
			offsetpacking = new CBoolValue();
			reverseTrayNumbers = new CBoolValue();
			ClassInitialize();
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			kopf_visible = Conversions.ToBoolean(cXmlSerializer.ReadField("kopf_visible"));
			sumpf_visible = Conversions.ToBoolean(cXmlSerializer.ReadField("sumpf_visible"));
			type_colf = Conversions.ToBoolean(cXmlSerializer.ReadField("type_colf"));
			scx = Conversions.ToDouble(cXmlSerializer.ReadField("scx"));
			scy = Conversions.ToDouble(cXmlSerializer.ReadField("scy"));
			mmx = Conversions.ToDouble(cXmlSerializer.ReadField("mmx"));
			mmy = Conversions.ToDouble(cXmlSerializer.ReadField("mmy"));
			scy_scale = Conversions.ToDouble(cXmlSerializer.ReadField("scy_scale"));
			scx_scale = Conversions.ToDouble(cXmlSerializer.ReadField("scx_scale"));
			select_meas.RawValue = Conversions.ToBoolean(cXmlSerializer.ReadField("select_meas"));
			meas_intern.RawValue = Conversions.ToBoolean(cXmlSerializer.ReadField("meas_intern"));
			nozzletab.RawValue = Conversions.ToBoolean(cXmlSerializer.ReadField("nozzletab"));
			select_descr.RawValue = Conversions.ToBoolean(cXmlSerializer.ReadField("select_descr"));
			descr_intern.RawValue = Conversions.ToBoolean(cXmlSerializer.ReadField("descr_intern"));
			inlet_visible = Conversions.ToBoolean(cXmlSerializer.ReadField("inlet_visible"));
			pessimistic_design.RawValue = Conversions.ToBoolean(cXmlSerializer.ReadField("pessimistic_design"));
			strtx = Conversions.ToDouble(cXmlSerializer.ReadField("strtx"));
			strty = Conversions.ToDouble(cXmlSerializer.ReadField("strty"));
			direc_object = Conversions.ToString(cXmlSerializer.ReadField("direc_object"));
			maxLNr_L = Conversions.ToShort(cXmlSerializer.ReadField("maxLNr_L"));
			maxLNr_G = Conversions.ToShort(cXmlSerializer.ReadField("maxLNr_G"));
			maxLNr_mannl_sec = Conversions.ToShort(cXmlSerializer.ReadField("maxLNr_mannl_sec"));
			pa_totalview_flag = Conversions.ToShort(cXmlSerializer.ReadField("pa_totalview_flag"));
			pack_label_offset = Conversions.ToDouble(cXmlSerializer.ReadField("pack_label_offset"));
			ForcedColumnType = (eColumnType)Conversions.ToInteger(cXmlSerializer.ReadField("ForcedColumnType"));
			offsetpacking.RawValue = Conversions.ToBoolean(cXmlSerializer.ReadField("OffsetPacking"));
			cXmlSerializer = null;
		}

		void ISerializable.Deserialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Deserialize
			this.Deserialize(aXmlSerializer);
		}

		private void Serialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.WriteField("kopf_visible", kopf_visible);
			cXmlSerializer.WriteField("sumpf_visible", sumpf_visible);
			cXmlSerializer.WriteField("type_colf", type_colf);
			cXmlSerializer.WriteField("scx", scx);
			cXmlSerializer.WriteField("scy", scy);
			cXmlSerializer.WriteField("mmx", mmx);
			cXmlSerializer.WriteField("mmy", mmy);
			cXmlSerializer.WriteField("scy_scale", scy_scale);
			cXmlSerializer.WriteField("scx_scale", scx_scale);
			cXmlSerializer.WriteField("select_meas", select_meas.RawValue);
			cXmlSerializer.WriteField("meas_intern", meas_intern.RawValue);
			cXmlSerializer.WriteField("nozzletab", nozzletab.RawValue);
			cXmlSerializer.WriteField("select_descr", select_descr.RawValue);
			cXmlSerializer.WriteField("descr_intern", descr_intern.RawValue);
			cXmlSerializer.WriteField("inlet_visible", inlet_visible);
			cXmlSerializer.WriteField("pessimistic_design", pessimistic_design.RawValue);
			cXmlSerializer.WriteField("strtx", strtx);
			cXmlSerializer.WriteField("strty", strty);
			cXmlSerializer.WriteField("direc_object", direc_object);
			cXmlSerializer.WriteField("maxLNr_L", maxLNr_L);
			cXmlSerializer.WriteField("maxLNr_G", maxLNr_G);
			cXmlSerializer.WriteField("maxLNr_mannl_sec", maxLNr_mannl_sec);
			cXmlSerializer.WriteField("pa_totalview_flag", pa_totalview_flag);
			cXmlSerializer.WriteField("pack_label_offset", pack_label_offset);
			cXmlSerializer.WriteField("ForcedColumnType", ForcedColumnType);
			cXmlSerializer.WriteField("OffsetPacking", offsetpacking.RawValue);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}
	}
}
