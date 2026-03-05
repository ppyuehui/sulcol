using System;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Graph;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CInternalVars
	{
		public double feed_abst_G_E;

		public double feed_abst_E_G;

		public double drawoff_abst_G_E;

		public double drawoff_abst_E_G;

		public double sigmabf;

		public double VGtf;

		public double VGbf;

		public double press_top_f;

		public double Liqfeed_flash_f;

		public double gew_total;

		public double capbf;

		public double SF;

		public double sigmatf;

		public string vt_mat_txt_f;

		public bool dirtf;

		public double NTSf;

		public double diamo;

		public string stylertf;

		public double cost_total_rtf;

		public short rt_mat_index_f;

		public string rt_mat_txt_f;

		public double weightrtf;

		public double totalf;

		public double maxloadrtf;

		public string rb_mat_txt_f;

		public double DiamG;

		public double FVgbf;

		public string stylesmf;

		public string rt_bmtype_f;

		public double Igbf;

		public double rt_ht_Tf;

		public double dw_Lamf;

		public double hg_Lamf;

		public double h_Lamf;

		public double b_Lamf;

		public double holdup_smf;

		public double dp_smf;

		public double cost_total_smf;

		public double weightsmF;

		public double verweilzeit_f;

		public double a_freef;

		public string mat_packf;

		public bool halfhgt_f;

		public double diam_nozzle_rec;

		public double rogbf;

		public double gbf;

		public double hgtf;

		public double pa_rehgt_f;

		public double lbf;

		public double gtf;

		public double rolbf;

		public double ltf;

		public double roltf;

		public string packtype_txtf;

		public string packtype_f;

		public bool supply_pack_f;

		public string vt_txt_f;

		public short vt_index_f;

		public double diamf;

		public double diam_max;

		public double diam_norm;

		public double diamf_alt;

		public double angle_konus;

		public short sm_index_f;

		public string sm_txt_f;

		public string sm_mat_txt_f;

		public bool isNutterRing;

		public double heightrtf;

		public double height_vtf;

		public string chimney_hat_f;

		public short sm_mat_index_f;

		public string gasdroff_type_f;

		public double gasdroff_diam_f;

		public string rt_txt_f;

		public string liqfeed_type_f;

		public double Liqfeed_load_f;

		public string liqdroff_type_f;

		public double liqdroff_diam_f;

		public double liqfeed_diam_f;

		public short liqfeed_index_f;

		public double mannl_diam_f;

		public double h_tropfr;

		public double b_ring;

		public short n_Ka_skf;

		public short sk_anzbm_f;

		public short supply_sm_f;

		public string SK_type_f;

		public short anz_beam;

		public short supply_rb_f;

		public short supply_rt_f;

		public short supply_vt_f;

		public short rt_index_f;

		public double b_lug;

		public double h_lug;

		public short n_HK_vtf;

		public double vt_diam_srohre_f;

		public bool vt_pipe_f;

		public short vt_anzrohre_f;

		public double h_beam;

		public double b_beam;

		public double h_vt_fuss;

		public double beam_hgtf;

		public double beam_weight;

		public double heightsmf;

		public double b_Kaf;

		public double sk_hgtbm_f;

		public bool pa_totalview;

		public double h_AK_vtf;

		public bool mixbed_f;

		public double h_HK_vtf;

		public double vt_anztr_f;

		public double vt_beam_hgt_f;

		public string vs_design_f;

		public double vt_diam_rohr_f;

		public short maxsec;

		public double ellipse_y_kopf;

		public double ellipse_y_sumpf;

		public double stU_diam;

		public double stO_diam;

		public string L_design;

		private double[] mhgt_E;

		private double[] mposx_E;

		private double[] mposx2_E;

		private double[] mposx3_E;

		private double[] mposx4_E;

		private double[] mposy_E;

		private double[] mposy_E_arr;

		private double[] mposx_E_arr;

		private double[] mcolhgt_bm;

		public short sec;

		public double diam_alt;

		public double rogtf;

		public double dy_konus;

		public double lamgr_hgt;

		public double lam_hgt;

		public double h_ring;

		public double d_abfl_sm;

		public double h_ringk;

		public short anz_abflr_sm;

		public double ablaufkanal_hgt;

		public double lam_abst;

		public double lam_br;

		public double lam_wehrhgt;

		public double rt_b_T_sk;

		public double rt_b_Tf;

		public double rt_s_T_sk;

		public double rt_s_Tf;

		public double rt_ht_T_sk;

		public double sm_anztr_GFK;

		public double rt_anztr_f;

		public double abst_sm_rt;

		public double h_kamin;

		public double abst_pack_vt;

		public double abst_pack_liqinlet;

		public double abst_vst_tropfr;

		public double diam_av;

		public string Liqfeed_fltype_f;

		public double VLtf;

		public double VLbf;

		public double Igtf;

		public double hlf;

		public double gew_packf;

		public double FVgtf;

		public double captf;

		public short vd_index_f;

		public double ipf;

		public short vt_mat_index_f;

		public double vs_afree_f;

		public double lmaxf;

		public double lminf;

		public double lslf;

		public string vd_txt_f;

		public string quality_txt_f;

		public short quality_index_f;

		public bool vs_foam_check_f;

		public double diam;

		public double weight_vtf;

		public double gew_holdup_vt;

		public double n_ak;

		public double HS;

		public double i_h_ak;

		public double i_a_ak;

		public double d_hole_vtf;

		public double style_vtf;

		public double cost_f1_vt;

		public double cost_f2_vt;

		public double cost_f3_vt;

		public double cost_total_vtf;

		public double gew_Holdup_vt_AK;

		public double gew_Holdup_vt_HK;

		public double holdup_vtf;

		public double a_ak_vtf;

		public double style_vt_z1;

		public double style_vt_z2;

		public double style_vt_z3;

		public double diam_pipe;

		public string vt_bmtype_f;

		public double vt_dp_f;

		public double gasfeed_diam_f;

		public string gasfeed_type_f;

		public short vs_design_index_f;

		public bool vs_mix_check_f;

		public bool vs_foam_check_fas;

		public double vr_height_f;

		public double vr_ovrlp_f;

		public double vr_nozzle_type_f;

		public double vr_n_nozzles_f;

		public double diam_ber;

		private CSection mSection;

		private CInternalVars mPrevSec;

		private CInternalVars mNextSec;

		private CInternalVars mLastSec;

		private CInternalVars mFirstSec;

		public DistributorTypeData distributortype;

		public double hgt_E
		{
			get
			{
				return mhgt_E[aType];
			}
			set
			{
				mhgt_E[aType] = value;
			}
		}

		public double posx_E
		{
			get
			{
				return mposx_E[aType];
			}
			set
			{
				mposx_E[aType] = value;
			}
		}

		public double posx2_E
		{
			get
			{
				return mposx2_E[aType];
			}
			set
			{
				mposx2_E[aType] = value;
			}
		}

		public double posx3_E
		{
			get
			{
				return mposx3_E[aType];
			}
			set
			{
				mposx3_E[aType] = value;
			}
		}

		public double posx4_E
		{
			get
			{
				return mposx4_E[aType];
			}
			set
			{
				mposx4_E[aType] = value;
			}
		}

		public double posy_E_arr
		{
			get
			{
				return mposy_E_arr[aType];
			}
			set
			{
				mposy_E_arr[aType] = value;
			}
		}

		public double posx_E_arr
		{
			get
			{
				return mposx_E_arr[aType];
			}
			set
			{
				mposx_E_arr[aType] = value;
			}
		}

		public double colhgt_bm
		{
			get
			{
				return mcolhgt_bm[aType];
			}
			set
			{
				mcolhgt_bm[aType] = value;
			}
		}

		public double posy_E
		{
			get
			{
				return mposy_E[aType];
			}
			set
			{
				mposy_E[aType] = value;
			}
		}

		public CInternalVars()
		{
			mhgt_E = new double[26];
			mposx_E = new double[26];
			mposx2_E = new double[26];
			mposx3_E = new double[26];
			mposx4_E = new double[26];
			mposy_E = new double[26];
			mposy_E_arr = new double[26];
			mposx_E_arr = new double[26];
			mcolhgt_bm = new double[26];
		}

		public CSection GetSection()
		{
			return mSection;
		}

		public void Init(CSection aSection)
		{
			mSection = aSection;
			if (aSection == null)
			{
				Interaction.MsgBox("No section defined!!");
				return;
			}
			mPrevSec = null;
			mNextSec = null;
			mLastSec = null;
			mFirstSec = null;
			checked
			{
				sec = (short)aSection.SectionNumber;
				maxsec = (short)mdlSulcolGlobals.gProject.SectionController.Last.SectionNumber;
				mixbed_f = aSection.Mixed.RawValue;
				supply_pack_f = aSection.IsSupply.RawValue;
				pa_totalview = aSection.TotalView;
				CSection cSection = aSection;
				this.set_hgt_E((short)10, cSection.SketchInfo.Height);
				this.set_posy_E((short)10, cSection.SketchInfo.PosY);
				this.set_posx_E((short)10, cSection.SketchInfo.PosX);
				this.set_colhgt_bm((short)10, cSection.SketchInfo.ColHeight);
				cSection = null;
				diam = aSection.GeometryData.Diameter.SI / 1000.0;
				diamf = diam;
				if ((maxsec > 1) & (sec != maxsec))
				{
					if (!aSection.IsLast())
					{
						diam_alt = aSection.NextSection.GeometryData.Diameter.SI / 1000.0;
					}
				}
				else if (sec == maxsec)
				{
					diam_alt = diam;
				}
				diam_av = Math.Sqrt(Math.Pow(diam, 2.0) * Math.PI / 4.0);
				gew_total = aSection.Weight.SI;
				CColumn column = mdlSulcolGlobals.gProject.Column;
				diam_max = column.GetMaxDiameter();
				column = null;
				press_top_f = mdlSulcolGlobals.gProject.Info.TopPressure.SI;
				CSketchElements sketchElements = mdlSulcolGlobals.gProject.Column.SketchElements;
				ellipse_y_kopf = sketchElements.Head.PosY;
				ellipse_y_sumpf = sketchElements.Foot.PosY;
				this.set_hgt_E((short)1, sketchElements.Sump.Height);
				this.set_posy_E((short)1, sketchElements.Sump.PosY);
				this.set_posx_E((short)1, sketchElements.Sump.PosX);
				this.set_colhgt_bm((short)1, sketchElements.Sump.ColHeight);
				this.set_hgt_E((short)16, sketchElements.Top.Height);
				this.set_posy_E((short)16, sketchElements.Top.PosY);
				this.set_posx_E((short)16, sketchElements.Top.PosX);
				this.set_colhgt_bm((short)16, sketchElements.Top.ColHeight);
				stU_diam = sketchElements.DiamBottomNozzle.SI;
				stO_diam = sketchElements.DiamTopNozzle.SI;
				sketchElements = null;
				CFluidData fluidData = aSection.fluidData;
				rogbf = fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoG.SI;
				rogtf = fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoG.SI;
				gbf = fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowG.SI;
				gtf = fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowG.SI;
				lbf = fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowL.SI;
				ltf = fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowL.SI;
				rolbf = fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoL.SI;
				roltf = fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoL.SI;
				VLtf = fluidData.get_Alignment(CSection.eAlignment.eaTop).EtaL.SI;
				VGtf = fluidData.get_Alignment(CSection.eAlignment.eaTop).EtaG.SI;
				VLbf = fluidData.get_Alignment(CSection.eAlignment.eaBottom).EtaL.SI;
				VGbf = fluidData.get_Alignment(CSection.eAlignment.eaBottom).EtaG.SI;
				sigmatf = fluidData.get_Alignment(CSection.eAlignment.eaTop).Sigma.SI;
				sigmabf = fluidData.get_Alignment(CSection.eAlignment.eaBottom).Sigma.SI;
				fluidData = null;
				switch (aSection.SectionType)
				{
				case CSection.eSectionType.stPacking:
				{
					CPackingResult calculatedResult2 = aSection.CalculatedResult;
					Igtf = calculatedResult2.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).LiquidLoad.SI;
					Igbf = calculatedResult2.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).LiquidLoad.SI;
					hlf = calculatedResult2.get_ResCase(CSection.eCase.ecDesign).AverageHoldup.SI;
					gew_packf = calculatedResult2.Weight.SI;
					FVgtf = calculatedResult2.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).FFactor.SI;
					FVgbf = calculatedResult2.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).FFactor.SI;
					captf = calculatedResult2.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaTop).Capacity.SI;
					capbf = calculatedResult2.get_ResCase(CSection.eCase.ecDesign).get_Alignment(CSection.eAlignment.eaBottom).Capacity.SI;
					calculatedResult2 = null;
					break;
				}
				case CSection.eSectionType.stTRAY:
				{
					CPackingResult calculatedResult = aSection.CalculatedResult;
					Igtf = aSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowL.SI / (Math.PI / 4.0 * Math.Pow(diam, 2.0) * aSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoL.SI);
					Igbf = aSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowL.SI / (Math.PI / 4.0 * Math.Pow(diam, 2.0) * aSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoL.SI);
					gew_packf = 1.0;
					FVgtf = aSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).FlowG.SI / (Math.PI * 900.0 * Math.Pow(diam, 2.0) * Math.Sqrt(aSection.fluidData.get_Alignment(CSection.eAlignment.eaTop).RhoG.SI));
					FVgbf = aSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).FlowG.SI / (Math.PI * 900.0 * Math.Pow(diam, 2.0) * Math.Sqrt(aSection.fluidData.get_Alignment(CSection.eAlignment.eaBottom).RhoG.SI));
					calculatedResult = null;
					break;
				}
				}
			}
			switch (aSection.SectionType)
			{
			case CSection.eSectionType.stPacking:
			{
				CPackingGeometry packingGeometryData = aSection.PackingGeometryData;
				isNutterRing = packingGeometryData.IsRing;
				hgtf = packingGeometryData.height.SI;
				packtype_f = Conversions.ToString((int)mdlPackingCalc.Packtxt2index(packingGeometryData.PackingType.RawValue));
				packtype_txtf = packingGeometryData.PackingType.RawValue;
				mat_packf = packingGeometryData.MaterialType.RawValue;
				vd_index_f = mdlPackingCalc.packingTypes[Conversions.ToInteger(packtype_f)].VdIndex;
				ipf = mdlPackingCalc.packingTypes[Conversions.ToInteger(packtype_f)].IpGroup;
				NTSf = packingGeometryData.NTSReq.SI;
				SF = packingGeometryData.Thickness.SI;
				pa_rehgt_f = packingGeometryData.ReserveHeight.SI;
				packingGeometryData = null;
				break;
			}
			case CSection.eSectionType.stTRAY:
			{
				CTrayGeometry trayGeometryData = aSection.TrayGeometryData;
				isNutterRing = false;
				hgtf = aSection.height.SI;
				packtype_f = Conversions.ToString((int)mdlPackingCalc.Packtxt2index(trayGeometryData.TrayType.RawValue));
				packtype_txtf = trayGeometryData.TrayType.RawValue;
				mat_packf = trayGeometryData.MaterialType.RawValue;
				vd_index_f = 1;
				ipf = 1.0;
				NTSf = trayGeometryData.NTSReq.SI;
				SF = trayGeometryData.Thickness.SI;
				trayGeometryData = null;
				break;
			}
			}
			CSectionInternals sectionInternals = aSection.SectionInternals;
			this.set_hgt_E((short)11, sectionInternals.ReserveHeightSketchInfo.Height);
			this.set_posy_E((short)11, sectionInternals.ReserveHeightSketchInfo.PosY);
			this.set_posx_E((short)11, sectionInternals.ReserveHeightSketchInfo.PosX);
			this.set_colhgt_bm((short)11, sectionInternals.ReserveHeightSketchInfo.ColHeight);
			this.set_hgt_E((short)17, sectionInternals.ConicalSegmentSketchInfo.Height);
			this.set_posx_E((short)17, sectionInternals.ConicalSegmentSketchInfo.PosX);
			this.set_posy_E((short)17, sectionInternals.ConicalSegmentSketchInfo.PosY);
			dy_konus = sectionInternals.ConicalSegmentSketchInfo.ColHeight;
			this.set_hgt_E((short)20, sectionInternals.OrientationGuideSketchInfo.Height);
			this.set_posx_E((short)20, sectionInternals.OrientationGuideSketchInfo.PosX);
			this.set_posy_E((short)20, sectionInternals.OrientationGuideSketchInfo.PosY);
			this.set_hgt_E((short)22, sectionInternals.OrientationGuide2SketchInfo.Height);
			this.set_posx_E((short)22, sectionInternals.OrientationGuide2SketchInfo.PosX);
			this.set_posy_E((short)22, sectionInternals.OrientationGuide2SketchInfo.PosY);
			this.set_hgt_E((short)5, sectionInternals.StraightLineSketchInfo.Height);
			this.set_posx_E((short)5, sectionInternals.StraightLineSketchInfo.PosX);
			this.set_posy_E((short)5, sectionInternals.StraightLineSketchInfo.PosY);
			this.set_hgt_E((short)4, sectionInternals.ManholeConeSketchInfo.Height);
			this.set_posx_E((short)4, sectionInternals.ManholeConeSketchInfo.PosX);
			this.set_posy_E((short)4, sectionInternals.ManholeConeSketchInfo.PosY);
			this.set_hgt_E((short)15, sectionInternals.FlanschSketchInfo.Height);
			this.set_posx_E((short)15, sectionInternals.FlanschSketchInfo.PosX);
			this.set_posy_E((short)15, sectionInternals.FlanschSketchInfo.PosY);
			this.set_colhgt_bm((short)15, sectionInternals.FlanschSketchInfo.ColHeight);
			feed_abst_E_G = sectionInternals.FeedDistanceE_G.SI;
			feed_abst_G_E = sectionInternals.FeedDistanceG_E.SI;
			drawoff_abst_E_G = sectionInternals.DrawoffDistanceE_G.SI;
			drawoff_abst_G_E = sectionInternals.DrawoffDistanceG_E.SI;
			sectionInternals = null;
			InternalBase internalBase = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(0)];
			CDistributor cDistributor = (CDistributor)internalBase;
			_IInternalResult iInternalResult = (_IInternalResult)aSection.SectionInternals.InternalResults[Conversions.ToString(0)];
			CDistributorResult cDistributorResult = (CDistributorResult)iInternalResult;
			InternalBase internalBase2 = internalBase;
			vt_txt_f = internalBase2.InternalType.RawValue;
			CStringValue internalType = internalBase2.InternalType;
			string aType = internalType.RawValue;
			short distributorIndex = mdlInternalsCalc.GetDistributorIndex(ref aType);
			internalType.RawValue = aType;
			vt_index_f = distributorIndex;
			if (vt_index_f >= 0)
			{
				distributortype = mdlSulcolGlobals.distributorTypes[vt_index_f];
			}
			else
			{
				distributortype = null;
			}
			vt_mat_txt_f = mdlSulcolGlobals.gProject.MaterialProvider.get_InternalMaterials(internalBase2.Material.RawValue).get_Description(CMaterialProvider.eMaterialMode.DIN);
			internalType = internalBase2.Material;
			aType = internalType.RawValue;
			short internalMaterialIndex = mdlInternalsCalc.GetInternalMaterialIndex(ref aType);
			internalType.RawValue = aType;
			vt_mat_index_f = internalMaterialIndex;
			supply_vt_f = (short)(0 - (internalBase2.Supply.RawValue ? 1 : 0));
			this.set_hgt_E((short)12, internalBase2.SketchInfo.Height);
			this.set_posx_E((short)12, internalBase2.SketchInfo.PosX);
			this.set_posy_E((short)12, internalBase2.SketchInfo.PosY);
			this.set_posy_E_arr((short)12, internalBase2.SketchInfo.PosYarr);
			this.set_posx_E_arr((short)12, internalBase2.SketchInfo.PosXarr);
			this.set_colhgt_bm((short)12, internalBase2.SketchInfo.ColHeight);
			if ((Operators.CompareString(internalBase2.InternalType.RawValue, "NONE", TextCompare: false) == 0) & !mSection.Mixed.RawValue)
			{
				h_HK_vtf = cDistributor.Height1.SI;
				h_AK_vtf = cDistributor.Height2.SI;
			}
			else
			{
				h_AK_vtf = cDistributorResult.AK.SI;
				h_HK_vtf = cDistributorResult.HK.SI;
			}
			internalBase2 = null;
			CDistributor cDistributor2 = cDistributor;
			dirtf = cDistributor2.Dirty.RawValue;
			lslf = cDistributor2.Lsl.SI;
			lmaxf = cDistributor2.Lmax.SI;
			lminf = cDistributor2.Lmin.SI;
			n_HK_vtf = cDistributor2.NoOfMC.get_RawValue(aForceThrough: false);
			vd_txt_f = Conversions.ToString((int)checked((short)Math.Round(cDistributor2.DripPointDensity.SI)));
			if (Operators.CompareString(vd_txt_f, "0", TextCompare: false) == 0)
			{
				vd_txt_f = "80";
			}
			if (Operators.CompareString(vt_txt_f, "NONE", TextCompare: false) == 0)
			{
				vd_txt_f = "0";
			}
			quality_txt_f = cDistributor2.Quality.RawValue;
			internalType = cDistributor2.Quality;
			aType = internalType.RawValue;
			short qualityIndex = mdlInternalsCalc.GetQualityIndex(ref aType);
			internalType.RawValue = aType;
			quality_index_f = qualityIndex;
			vs_foam_check_f = cDistributor2.FoamingSystem.RawValue;
			h_vt_fuss = cDistributor2.FootHeight;
			vs_design_f = cDistributor2.Design.RawValue;
			internalType = cDistributor2.Design;
			aType = internalType.RawValue;
			short num = mdlInternalsCalc.zuw_designtxt_designindex(ref aType);
			internalType.RawValue = aType;
			vs_design_index_f = num;
			vs_mix_check_f = cDistributor2.HasMixingSystem.RawValue;
			vs_foam_check_fas = cDistributor2.FoamingSystem.RawValue;
			vs_afree_f = cDistributor2.FreeAreaInPercent.SI;
			vr_height_f = cDistributor2.HeightOverPacking.SI;
			vr_ovrlp_f = cDistributor2.Overlap.SI;
			vr_nozzle_type_f = cDistributor2.NozzleType.SI;
			if (vr_height_f != 0.0)
			{
				vr_n_nozzles_f = vr_ovrlp_f / (Math.PI * Math.Pow(Math.Tan(vr_nozzle_type_f / 2.0 / 180.0 * Math.PI), 2.0) * Math.Pow(vr_height_f, 2.0));
			}
			cDistributor2 = null;
			_IInternalResult iInternalResult2 = iInternalResult;
			height_vtf = iInternalResult2.Height.SI;
			weight_vtf = iInternalResult2.Weight.SI;
			cost_total_vtf = iInternalResult2.CostFactor.SI;
			iInternalResult2 = null;
			CDistributorResult cDistributorResult2 = cDistributorResult;
			if (Operators.CompareString(vt_txt_f, "VRD", TextCompare: false) != 0)
			{
				d_hole_vtf = cDistributorResult2.HoleDiameter.SI;
			}
			holdup_vtf = cDistributorResult2.HoldUp.SI;
			a_ak_vtf = cDistributorResult2.AAK.SI;
			vt_diam_rohr_f = cDistributorResult2.DiamPipe.SI;
			vt_anzrohre_f = cDistributorResult2.NumberOfPipes.get_RawValue(aForceThrough: false);
			vt_diam_srohre_f = cDistributorResult2.DiamSidePipes.SI;
			vt_anztr_f = cDistributorResult2.NumberOfBeams.get_RawValue(aForceThrough: false);
			vt_beam_hgt_f = cDistributorResult2.BeamHeight.SI;
			vt_bmtype_f = cDistributorResult2.BeamType.RawValue;
			vt_dp_f = cDistributorResult2.Dp.SI;
			vt_pipe_f = cDistributorResult2.HasDropPipes.RawValue;
			cDistributorResult2 = null;
			internalBase = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(1)];
			CCollector cCollector = (CCollector)internalBase;
			iInternalResult = (_IInternalResult)aSection.SectionInternals.InternalResults[Conversions.ToString(1)];
			CCollectorResult cCollectorResult = (CCollectorResult)iInternalResult;
			InternalBase internalBase3 = internalBase;
			this.set_hgt_E((short)6, internalBase3.SketchInfo.Height);
			this.set_posx_E((short)6, internalBase3.SketchInfo.PosX);
			this.set_posy_E((short)6, internalBase3.SketchInfo.PosY);
			this.set_posx_E_arr((short)6, internalBase3.SketchInfo.PosXarr);
			this.set_posy_E_arr((short)6, internalBase3.SketchInfo.PosYarr);
			this.set_colhgt_bm((short)6, internalBase3.SketchInfo.ColHeight);
			sm_txt_f = internalBase3.InternalType.RawValue;
			sm_index_f = mdlSupport.GetArrayIndex(sm_txt_f, mdlSulcolGlobals.smtype);
			if (Strings.Len(internalBase3.Material.RawValue) != 0)
			{
				sm_mat_txt_f = mdlSulcolGlobals.gProject.MaterialProvider.get_InternalMaterials(internalBase3.Material.RawValue).get_Description(CMaterialProvider.eMaterialMode.DIN);
			}
			sm_mat_index_f = mdlInternalsCalc.GetInternalMaterialIndex(ref sm_mat_txt_f);
			supply_sm_f = (short)(0 - (internalBase3.Supply.RawValue ? 1 : 0));
			internalBase3 = null;
			CCollector cCollector2 = cCollector;
			SK_type_f = cCollector2.SKType.RawValue;
			a_freef = cCollector2.FreeAreaInPercent.SI;
			chimney_hat_f = cCollector2.ChimneyHat.RawValue;
			verweilzeit_f = cCollector2.ResidenceTime.SI;
			sk_hgtbm_f = cCollector2.BeamHeight.SI;
			sk_anzbm_f = cCollector2.NumberOfBeams.get_RawValue(aForceThrough: false);
			this.set_hgt_E((short)7, cCollector2.FeedLiquidCollectorSketchInfo.Height);
			this.set_posy_E((short)7, cCollector2.FeedLiquidCollectorSketchInfo.PosY);
			this.set_posx_E((short)7, cCollector2.FeedLiquidCollectorSketchInfo.PosX);
			this.set_posy_E_arr((short)7, cCollector2.FeedLiquidCollectorSketchInfo.PosYarr);
			this.set_posx_E_arr((short)7, cCollector2.FeedLiquidCollectorSketchInfo.PosXarr);
			this.set_colhgt_bm((short)7, cCollector2.FeedLiquidCollectorSketchInfo.ColHeight);
			cCollector2 = null;
			_IInternalResult iInternalResult3 = iInternalResult;
			heightsmf = iInternalResult3.Height.SI;
			weightsmF = iInternalResult3.Weight.SI;
			cost_total_smf = iInternalResult3.CostFactor.SI;
			iInternalResult3 = null;
			CCollectorResult cCollectorResult2 = cCollectorResult;
			dp_smf = cCollectorResult2.Dp.SI;
			holdup_smf = cCollectorResult2.HoldUp.SI;
			b_Kaf = cCollectorResult2.BKaf.SI;
			n_Ka_skf = checked((short)Math.Round(cCollectorResult2.NKaSkf.SI));
			b_Lamf = cCollectorResult2.BLamf.SI;
			h_Lamf = cCollectorResult2.HLamf.SI;
			hg_Lamf = cCollectorResult2.HGLamf.SI;
			dw_Lamf = cCollectorResult2.DWLamf.SI;
			lam_wehrhgt = cCollectorResult2.LamWeirHeight.SI;
			rt_b_Tf = cCollectorResult2.RtBTf.SI;
			rt_s_Tf = cCollectorResult2.RtSTf.SI;
			rt_ht_Tf = cCollectorResult2.RtHtTf.SI;
			rt_ht_T_sk = cCollectorResult2.RtHtTsk.SI;
			ablaufkanal_hgt = cCollectorResult2.DischargeConduitHeight.SI;
			h_kamin = cCollectorResult2.ChimneyHeight.SI;
			cCollectorResult2 = null;
			internalBase = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(2)];
			CSupport cSupport = (CSupport)internalBase;
			iInternalResult = (_IInternalResult)aSection.SectionInternals.InternalResults[Conversions.ToString(2)];
			CSupportResult cSupportResult = (CSupportResult)iInternalResult;
			InternalBase internalBase4 = internalBase;
			this.set_hgt_E((short)9, internalBase4.SketchInfo.Height);
			this.set_posx_E((short)9, internalBase4.SketchInfo.PosX);
			this.set_posy_E((short)9, internalBase4.SketchInfo.PosY);
			this.set_colhgt_bm((short)9, internalBase4.SketchInfo.ColHeight);
			rt_txt_f = internalBase4.InternalType.RawValue;
			rt_index_f = mdlSupport.GetArrayIndex(rt_txt_f, mdlSulcolGlobals.typert);
			if (Strings.Len(internalBase4.Material.RawValue) != 0)
			{
				rt_mat_txt_f = mdlSulcolGlobals.gProject.MaterialProvider.get_InternalMaterials(internalBase4.Material.RawValue).get_Description(CMaterialProvider.eMaterialMode.DIN);
			}
			rt_mat_index_f = mdlInternalsCalc.GetInternalMaterialIndex(ref rt_mat_txt_f);
			supply_rt_f = (short)(0 - (internalBase4.Supply.RawValue ? 1 : 0));
			internalBase4 = null;
			CSupport cSupport2 = cSupport;
			rb_mat_txt_f = cSupport2.BeamMaterial.RawValue;
			supply_rb_f = (short)(0 - (cSupport2.BeamSupply.RawValue ? 1 : 0));
			h_lug = cSupport2.LugHeight.SI;
			b_lug = cSupport2.LugWidth.SI;
			h_ring = cSupport2.RingHeight.SI;
			b_ring = cSupport2.RingWidth.SI;
			cSupport2 = null;
			_IInternalResult iInternalResult4 = iInternalResult;
			heightrtf = iInternalResult4.Height.SI;
			weightrtf = iInternalResult4.Weight.SI;
			cost_total_rtf = iInternalResult4.CostFactor.SI;
			iInternalResult4 = null;
			CSupportResult cSupportResult2 = cSupportResult;
			rt_anztr_f = cSupportResult2.NumberOfBeams.get_RawValue(aForceThrough: false);
			totalf = cSupportResult2.TotalLoad.SI;
			beam_hgtf = cSupportResult2.BeamHeight.SI;
			beam_weight = cSupportResult2.BeamWeight.SI;
			rt_bmtype_f = cSupportResult2.BeamType.RawValue;
			maxloadrtf = cSupportResult2.MaxLoad.SI;
			cSupportResult2 = null;
			internalBase = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(3)];
			CManhole cManhole = (CManhole)internalBase;
			InternalBase internalBase5 = internalBase;
			this.set_hgt_E((short)14, internalBase5.SketchInfo.Height);
			this.set_posx_E((short)14, internalBase5.SketchInfo.PosX);
			this.set_posy_E((short)14, internalBase5.SketchInfo.PosY);
			this.set_posx_E_arr((short)14, internalBase5.SketchInfo.PosXarr);
			this.set_posy_E_arr((short)14, internalBase5.SketchInfo.PosYarr);
			this.set_colhgt_bm((short)14, internalBase5.SketchInfo.ColHeight);
			internalBase5 = null;
			CManhole cManhole2 = cManhole;
			mannl_diam_f = cManhole2.ManholeDiameter.SI;
			cManhole2 = null;
			internalBase = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(4)];
			CFeedGas cFeedGas = (CFeedGas)internalBase;
			CSketchInfo sketchInfo = internalBase.SketchInfo;
			this.set_hgt_E((short)2, sketchInfo.Height);
			this.set_posx_E((short)2, sketchInfo.PosX);
			this.set_posy_E((short)2, sketchInfo.PosY);
			this.set_posy_E_arr((short)2, sketchInfo.PosYarr);
			this.set_posx_E_arr((short)2, sketchInfo.PosXarr);
			this.set_colhgt_bm((short)2, sketchInfo.ColHeight);
			sketchInfo = null;
			InternalBase internalBase6 = internalBase;
			gasfeed_type_f = internalBase6.InternalType.RawValue;
			internalBase6 = null;
			CFeedGas cFeedGas2 = cFeedGas;
			gasfeed_diam_f = cFeedGas2.NozzleDiameter.SI;
			DiamG = gasfeed_diam_f;
			cFeedGas2 = null;
			internalBase = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(5)];
			CFeedLiquid cFeedLiquid = (CFeedLiquid)internalBase;
			InternalBase internalBase7 = internalBase;
			liqfeed_type_f = internalBase7.InternalType.RawValue;
			liqfeed_index_f = mdlSketch.zuw_liqinltxt_liqinlindex(liqfeed_type_f);
			internalBase7 = null;
			CFeedLiquid cFeedLiquid2 = cFeedLiquid;
			liqfeed_diam_f = cFeedLiquid2.NozzleDiameter.SI;
			Liqfeed_fltype_f = cFeedLiquid2.FlashSystem.ValueAsString;
			cFeedLiquid2 = null;
			CSketchInfo sketchInfo2 = internalBase.SketchInfo;
			this.set_hgt_E((short)13, sketchInfo2.Height);
			this.set_posx_E((short)13, sketchInfo2.PosX);
			this.set_posy_E((short)13, sketchInfo2.PosY);
			this.set_posx_E_arr((short)13, sketchInfo2.PosXarr);
			this.set_posy_E_arr((short)13, sketchInfo2.PosYarr);
			this.set_colhgt_bm((short)13, sketchInfo2.ColHeight);
			sketchInfo2 = null;
			internalBase = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(6)];
			CDrawoffGas cDrawoffGas = (CDrawoffGas)internalBase;
			InternalBase internalBase8 = internalBase;
			gasdroff_type_f = internalBase8.InternalType.RawValue;
			internalBase8 = null;
			CDrawoffGas cDrawoffGas2 = cDrawoffGas;
			gasdroff_diam_f = cDrawoffGas2.NozzleDiameter.SI;
			cDrawoffGas2 = null;
			CSketchInfo sketchInfo3 = internalBase.SketchInfo;
			this.set_hgt_E((short)3, sketchInfo3.Height);
			this.set_posx_E((short)3, sketchInfo3.PosX);
			this.set_posy_E((short)3, sketchInfo3.PosY);
			this.set_posy_E_arr((short)3, sketchInfo3.PosYarr);
			this.set_posx_E_arr((short)3, sketchInfo3.PosXarr);
			this.set_colhgt_bm((short)3, sketchInfo3.ColHeight);
			sketchInfo3 = null;
			internalBase = (InternalBase)aSection.SectionInternals.Internals[Conversions.ToString(7)];
			CDrawoffLiquid cDrawoffLiquid = (CDrawoffLiquid)internalBase;
			InternalBase internalBase9 = internalBase;
			liqdroff_type_f = internalBase9.InternalType.RawValue;
			internalBase9 = null;
			CDrawoffLiquid cDrawoffLiquid2 = cDrawoffLiquid;
			liqdroff_diam_f = cDrawoffLiquid2.NozzleDiameter.SI;
			cDrawoffLiquid2 = null;
			CSketchInfo sketchInfo4 = internalBase.SketchInfo;
			sketchInfo4 = null;
		}

		public void WriteBack()
		{
			if (mFirstSec != null)
			{
				mFirstSec.WriteBack();
			}
			if (mPrevSec != null)
			{
				mPrevSec.WriteBack();
			}
			if ((mNextSec != null) & !mSection.IsLast())
			{
				mNextSec.WriteBack();
			}
			if (mLastSec != null)
			{
				mLastSec.WriteBack();
			}
			mSection.TotalView = pa_totalview;
			mSection.Weight.SI = gew_total;
			CSketchInfo sketchInfo = mSection.SketchInfo;
			sketchInfo.PosX = this.get_posx_E((short)10);
			sketchInfo.PosY = this.get_posy_E((short)10);
			sketchInfo.Height = this.get_hgt_E((short)10);
			sketchInfo.ColHeight = this.get_colhgt_bm((short)10);
			sketchInfo = null;
			CSectionInternals sectionInternals = mSection.SectionInternals;
			sectionInternals.ReserveHeightSketchInfo.Height = this.get_hgt_E((short)11);
			sectionInternals.ReserveHeightSketchInfo.PosY = this.get_posy_E((short)11);
			sectionInternals.ReserveHeightSketchInfo.PosX = this.get_posx_E((short)11);
			sectionInternals.ReserveHeightSketchInfo.ColHeight = this.get_colhgt_bm((short)11);
			sectionInternals.ConicalSegmentSketchInfo.Height = this.get_hgt_E((short)17);
			sectionInternals.ConicalSegmentSketchInfo.PosX = this.get_posx_E((short)17);
			sectionInternals.ConicalSegmentSketchInfo.PosY = this.get_posy_E((short)17);
			sectionInternals.ConicalSegmentSketchInfo.ColHeight = dy_konus;
			sectionInternals.OrientationGuideSketchInfo.Height = this.get_hgt_E((short)20);
			sectionInternals.OrientationGuideSketchInfo.PosX = this.get_posx_E((short)20);
			sectionInternals.OrientationGuideSketchInfo.PosY = this.get_posy_E((short)20);
			sectionInternals.OrientationGuide2SketchInfo.Height = this.get_hgt_E((short)22);
			sectionInternals.OrientationGuide2SketchInfo.PosX = this.get_posx_E((short)22);
			sectionInternals.OrientationGuide2SketchInfo.PosY = this.get_posy_E((short)22);
			sectionInternals.StraightLineSketchInfo.Height = this.get_hgt_E((short)5);
			sectionInternals.StraightLineSketchInfo.PosX = this.get_posx_E((short)5);
			sectionInternals.StraightLineSketchInfo.PosY = this.get_posy_E((short)5);
			sectionInternals.ManholeConeSketchInfo.Height = this.get_hgt_E((short)4);
			sectionInternals.ManholeConeSketchInfo.PosX = this.get_posx_E((short)4);
			sectionInternals.ManholeConeSketchInfo.PosY = this.get_posy_E((short)4);
			sectionInternals.FlanschSketchInfo.Height = this.get_hgt_E((short)15);
			sectionInternals.FlanschSketchInfo.PosX = this.get_posx_E((short)15);
			sectionInternals.FlanschSketchInfo.PosY = this.get_posy_E((short)15);
			sectionInternals.FlanschSketchInfo.ColHeight = this.get_colhgt_bm((short)15);
			sectionInternals.FeedDistanceE_G.SI = feed_abst_E_G;
			sectionInternals.FeedDistanceG_E.SI = feed_abst_G_E;
			sectionInternals.DrawoffDistanceE_G.SI = drawoff_abst_E_G;
			sectionInternals.DrawoffDistanceG_E.SI = drawoff_abst_G_E;
			sectionInternals = null;
			InternalBase internalBase = (InternalBase)mSection.SectionInternals.Internals[Conversions.ToString(0)];
			CDistributor cDistributor = (CDistributor)internalBase;
			_IInternalResult iInternalResult = (_IInternalResult)mSection.SectionInternals.InternalResults[Conversions.ToString(0)];
			CDistributorResult cDistributorResult = (CDistributorResult)iInternalResult;
			InternalBase internalBase2 = internalBase;
			internalBase2.InternalType.RawValue = vt_txt_f;
			internalBase2.Material.RawValue = mdlSulcolGlobals.gProject.MaterialProvider.get_InternalMaterials(vt_mat_txt_f).get_Description(CMaterialProvider.eMaterialMode.UNDEF);
			internalBase2 = null;
			CSketchInfo sketchInfo2 = internalBase.SketchInfo;
			sketchInfo2.Height = this.get_hgt_E((short)12);
			sketchInfo2.PosX = this.get_posx_E((short)12);
			sketchInfo2.PosY = this.get_posy_E((short)12);
			sketchInfo2.PosXarr = this.get_posx_E_arr((short)12);
			sketchInfo2.PosYarr = this.get_posy_E_arr((short)12);
			sketchInfo2.ColHeight = this.get_colhgt_bm((short)12);
			sketchInfo2 = null;
			CDistributor cDistributor2 = cDistributor;
			cDistributor2.FootHeight = h_vt_fuss;
			cDistributor2.Quality.RawValue = quality_txt_f;
			cDistributor2.DripPointDensity.SI = mdlSupport.CNum(vd_txt_f);
			cDistributor2.Lsl.SI = lslf;
			cDistributor2.NoOfMC.set_RawValue(aForceThrough: false, n_HK_vtf);
			cDistributor2 = null;
			_IInternalResult iInternalResult2 = iInternalResult;
			iInternalResult2.Height.SI = height_vtf;
			iInternalResult2.Weight.SI = weight_vtf;
			iInternalResult2.CostFactor.SI = cost_total_vtf;
			iInternalResult2 = null;
			CDistributorResult cDistributorResult2 = cDistributorResult;
			if (Operators.CompareString(vt_txt_f, "VRD", TextCompare: false) != 0)
			{
				cDistributorResult2.HoleDiameter.SI = d_hole_vtf;
			}
			else
			{
				cDistributorResult2.HoleDensityForVRD.SI = vr_n_nozzles_f;
			}
			cDistributorResult2.HoldUp.SI = holdup_vtf;
			cDistributorResult2.HK.SI = h_HK_vtf;
			cDistributorResult2.AK.SI = h_AK_vtf;
			cDistributorResult2.AAK.SI = a_ak_vtf;
			cDistributorResult2.DiamPipe.SI = vt_diam_rohr_f;
			cDistributorResult2.NumberOfPipes.set_RawValue(aForceThrough: false, vt_anzrohre_f);
			cDistributorResult2.DiamSidePipes.SI = vt_diam_srohre_f;
			checked
			{
				cDistributorResult2.NumberOfBeams.set_RawValue(aForceThrough: false, (short)Math.Round(vt_anztr_f));
				cDistributorResult2.BeamHeight.SI = vt_beam_hgt_f;
				cDistributorResult2.BeamType.RawValue = vt_bmtype_f;
				cDistributorResult2.Dp.SI = vt_dp_f;
				cDistributorResult2.HasDropPipes.RawValue = vt_pipe_f;
				cDistributorResult2.LmaxAbs.SI = lmaxf / 100.0 * Igtf * Math.Pow(diam, 2.0) * Math.PI / 4.0;
				cDistributorResult2.LminAbs.SI = lminf / 100.0 * Igtf * Math.Pow(diam, 2.0) * Math.PI / 4.0;
				cDistributorResult2.LSLAbs.SI = lslf / 100.0 * Igtf * Math.Pow(diam, 2.0) * Math.PI / 4.0;
				cDistributorResult2 = null;
				internalBase = (InternalBase)mSection.SectionInternals.Internals[Conversions.ToString(2)];
				iInternalResult = (_IInternalResult)mSection.SectionInternals.InternalResults[Conversions.ToString(2)];
				CSupport cSupport = (CSupport)internalBase;
				CSupportResult cSupportResult = (CSupportResult)iInternalResult;
				InternalBase internalBase3 = internalBase;
				internalBase3.InternalType.RawValue = rt_txt_f;
				internalBase3.Material.RawValue = mdlSulcolGlobals.gProject.MaterialProvider.get_InternalMaterials(rt_mat_txt_f).get_Description(CMaterialProvider.eMaterialMode.UNDEF);
				internalBase3 = null;
				CSupport cSupport2 = cSupport;
				cSupport2.BeamMaterial.RawValue = rb_mat_txt_f;
				cSupport2.LugHeight.SI = h_lug;
				cSupport2.LugWidth.SI = b_lug;
				cSupport2.RingHeight.SI = h_ring;
				cSupport2.RingWidth.SI = b_ring;
				cSupport2 = null;
				CSketchInfo sketchInfo3 = internalBase.SketchInfo;
				sketchInfo3.Height = this.get_hgt_E((short)9);
				sketchInfo3.PosX = this.get_posx_E((short)9);
				sketchInfo3.PosY = this.get_posy_E((short)9);
				sketchInfo3.ColHeight = this.get_colhgt_bm((short)9);
				sketchInfo3 = null;
				_IInternalResult iInternalResult3 = iInternalResult;
				iInternalResult3.CostFactor.SI = cost_total_rtf;
				iInternalResult3.Height.SI = heightrtf;
				iInternalResult3.Weight.SI = weightrtf;
				iInternalResult3 = null;
				CSupportResult cSupportResult2 = cSupportResult;
				cSupportResult2.NumberOfBeams.set_RawValue(aForceThrough: false, (short)Math.Round(rt_anztr_f));
				cSupportResult2.TotalLoad.SI = totalf;
				cSupportResult2.BeamHeight.SI = beam_hgtf;
				cSupportResult2.BeamWeight.SI = beam_weight;
				cSupportResult2.BeamType.RawValue = rt_bmtype_f;
				cSupportResult2.MaxLoad.SI = maxloadrtf;
				cSupportResult2 = null;
				internalBase = (InternalBase)mSection.SectionInternals.Internals[Conversions.ToString(1)];
				CCollector cCollector = (CCollector)internalBase;
				InternalBase internalBase4 = internalBase;
				internalBase4.InternalType.RawValue = sm_txt_f;
				internalBase4.Material.RawValue = mdlSulcolGlobals.gProject.MaterialProvider.get_InternalMaterials(sm_mat_txt_f).get_Description(CMaterialProvider.eMaterialMode.UNDEF);
				internalBase4 = null;
				CSketchInfo sketchInfo4 = internalBase.SketchInfo;
				sketchInfo4.Height = this.get_hgt_E((short)6);
				sketchInfo4.PosX = this.get_posx_E((short)6);
				sketchInfo4.PosY = this.get_posy_E((short)6);
				sketchInfo4.PosXarr = this.get_posx_E_arr((short)6);
				sketchInfo4.PosYarr = this.get_posy_E_arr((short)6);
				sketchInfo4.ColHeight = this.get_colhgt_bm((short)6);
				sketchInfo4 = null;
				CCollector cCollector2 = cCollector;
				cCollector2.SKType.RawValue = SK_type_f;
				cCollector2.ChimneyHat.RawValue = chimney_hat_f;
				cCollector2.ResidenceTime.SI = verweilzeit_f;
				cCollector2.BeamHeight.SI = sk_hgtbm_f;
				cCollector2.NumberOfBeams.set_RawValue(aForceThrough: false, sk_anzbm_f);
				cCollector2.FreeAreaInPercent.SI = a_freef;
				cCollector2.FeedLiquidCollectorSketchInfo.Height = this.get_hgt_E((short)7);
				cCollector2.FeedLiquidCollectorSketchInfo.PosY = this.get_posy_E((short)7);
				cCollector2.FeedLiquidCollectorSketchInfo.PosX = this.get_posx_E((short)7);
				cCollector2.FeedLiquidCollectorSketchInfo.PosYarr = this.get_posy_E_arr((short)7);
				cCollector2.FeedLiquidCollectorSketchInfo.PosXarr = this.get_posx_E_arr((short)7);
				cCollector2.FeedLiquidCollectorSketchInfo.ColHeight = this.get_colhgt_bm((short)7);
				cCollector2 = null;
				iInternalResult = (_IInternalResult)mSection.SectionInternals.InternalResults[Conversions.ToString(1)];
				CCollectorResult cCollectorResult = (CCollectorResult)iInternalResult;
				_IInternalResult iInternalResult4 = iInternalResult;
				iInternalResult4.Height.SI = heightsmf;
				if (iInternalResult4.Height.IsUserInput && iInternalResult4.Height.SI < heightsmf)
				{
					iInternalResult4.Height.WarningMessage = "Height not sufficient, consult tray expert";
				}
				iInternalResult4.Weight.SI = weightsmF;
				iInternalResult4.CostFactor.SI = cost_total_smf;
				iInternalResult4 = null;
				CCollectorResult cCollectorResult2 = cCollectorResult;
				cCollectorResult2.Dp.SI = dp_smf;
				cCollectorResult2.HoldUp.SI = holdup_smf;
				cCollectorResult2.BKaf.SI = b_Kaf;
				cCollectorResult2.NKaSkf.SI = n_Ka_skf;
				cCollectorResult2.BLamf.SI = b_Lamf;
				cCollectorResult2.HLamf.SI = h_Lamf;
				cCollectorResult2.HGLamf.SI = hg_Lamf;
				cCollectorResult2.DWLamf.SI = dw_Lamf;
				cCollectorResult2.LamWeirHeight.SI = lam_wehrhgt;
				cCollectorResult2.RtBTf.SI = rt_b_Tf;
				cCollectorResult2.RtSTf.SI = rt_s_Tf;
				cCollectorResult2.RtHtTf.SI = rt_ht_Tf;
				cCollectorResult2.RtHtTsk.SI = rt_ht_T_sk;
				cCollectorResult2.DischargeConduitHeight.SI = ablaufkanal_hgt;
				cCollectorResult2.ChimneyHeight.SI = h_kamin;
				cCollectorResult2 = null;
				internalBase = (InternalBase)mSection.SectionInternals.Internals[Conversions.ToString(3)];
				CManhole cManhole = (CManhole)internalBase;
				CSketchInfo sketchInfo5 = internalBase.SketchInfo;
				sketchInfo5.Height = this.get_hgt_E((short)14);
				sketchInfo5.PosX = this.get_posx_E((short)14);
				sketchInfo5.PosY = this.get_posy_E((short)14);
				sketchInfo5.PosXarr = this.get_posx_E_arr((short)14);
				sketchInfo5.PosYarr = this.get_posy_E_arr((short)14);
				sketchInfo5.ColHeight = this.get_colhgt_bm((short)14);
				sketchInfo5 = null;
				CManhole cManhole2 = cManhole;
				cManhole2.ManholeDiameter.SI = mannl_diam_f;
				cManhole2 = null;
				internalBase = (InternalBase)mSection.SectionInternals.Internals[Conversions.ToString(4)];
				CFeedGas cFeedGas = (CFeedGas)internalBase;
				InternalBase internalBase5 = internalBase;
				internalBase5.InternalType.RawValue = gasfeed_type_f;
				internalBase5 = null;
				CFeedGas cFeedGas2 = cFeedGas;
				cFeedGas2.NozzleDiameter.SI = gasfeed_diam_f;
				cFeedGas2 = null;
				CSketchInfo sketchInfo6 = internalBase.SketchInfo;
				sketchInfo6.Height = this.get_hgt_E((short)2);
				sketchInfo6.PosX = this.get_posx_E((short)2);
				sketchInfo6.PosY = this.get_posy_E((short)2);
				sketchInfo6.PosXarr = this.get_posx_E_arr((short)2);
				sketchInfo6.PosYarr = this.get_posy_E_arr((short)2);
				sketchInfo6.ColHeight = this.get_colhgt_bm((short)2);
				sketchInfo6 = null;
				internalBase = (InternalBase)mSection.SectionInternals.Internals[Conversions.ToString(5)];
				CFeedLiquid cFeedLiquid = (CFeedLiquid)internalBase;
				InternalBase internalBase6 = internalBase;
				if (sec == 0)
				{
					if (Operators.CompareString(NextSec().vt_txt_f, "NONE", TextCompare: false) != 0)
					{
						internalBase6.InternalType.RawValue = mdlSketch.zuw_liqinlindex_liqinltxt(liqfeed_index_f);
					}
				}
				else
				{
					internalBase6.InternalType.RawValue = liqfeed_type_f;
				}
				internalBase6 = null;
				CFeedLiquid cFeedLiquid2 = cFeedLiquid;
				cFeedLiquid2.NozzleDiameter.SI = liqfeed_diam_f;
				cFeedLiquid2 = null;
				CSketchInfo sketchInfo7 = internalBase.SketchInfo;
				sketchInfo7.Height = this.get_hgt_E((short)13);
				sketchInfo7.PosX = this.get_posx_E((short)13);
				sketchInfo7.PosXarr = this.get_posx_E_arr((short)13);
				sketchInfo7.PosY = this.get_posy_E((short)13);
				sketchInfo7.PosYarr = this.get_posy_E_arr((short)13);
				sketchInfo7.ColHeight = this.get_colhgt_bm((short)13);
				sketchInfo7 = null;
				internalBase = (InternalBase)mSection.SectionInternals.Internals[Conversions.ToString(6)];
				CDrawoffGas cDrawoffGas = (CDrawoffGas)internalBase;
				InternalBase internalBase7 = internalBase;
				internalBase7.InternalType.RawValue = gasdroff_type_f;
				internalBase7 = null;
				CDrawoffGas cDrawoffGas2 = cDrawoffGas;
				cDrawoffGas2.NozzleDiameter.SI = gasdroff_diam_f;
				cDrawoffGas2 = null;
				CSketchInfo sketchInfo8 = internalBase.SketchInfo;
				sketchInfo8.Height = this.get_hgt_E((short)3);
				sketchInfo8.PosX = this.get_posx_E((short)3);
				sketchInfo8.PosY = this.get_posy_E((short)3);
				sketchInfo8.PosYarr = this.get_posy_E_arr((short)3);
				sketchInfo8.PosXarr = this.get_posx_E_arr((short)3);
				sketchInfo8.ColHeight = this.get_colhgt_bm((short)3);
				sketchInfo8 = null;
				internalBase = (InternalBase)mSection.SectionInternals.Internals[Conversions.ToString(7)];
				CDrawoffLiquid cDrawoffLiquid = (CDrawoffLiquid)internalBase;
				InternalBase internalBase8 = internalBase;
				internalBase8.InternalType.RawValue = liqdroff_type_f;
				internalBase8 = null;
				CDrawoffLiquid cDrawoffLiquid2 = cDrawoffLiquid;
				cDrawoffLiquid2.NozzleDiameter.SI = liqdroff_diam_f;
				cDrawoffLiquid2 = null;
				CSketchInfo sketchInfo9 = internalBase.SketchInfo;
				sketchInfo9 = null;
				CSketchElements sketchElements = mdlSulcolGlobals.gProject.Column.SketchElements;
				sketchElements.Head.PosY = ellipse_y_kopf;
				sketchElements.Foot.PosY = ellipse_y_sumpf;
				sketchElements.Sump.Height = this.get_hgt_E((short)1);
				sketchElements.Sump.PosY = this.get_posy_E((short)1);
				sketchElements.Sump.PosX = this.get_posx_E((short)1);
				sketchElements.Sump.ColHeight = this.get_colhgt_bm((short)1);
				sketchElements.Top.Height = this.get_hgt_E((short)16);
				sketchElements.Top.PosY = this.get_posy_E((short)16);
				sketchElements.Top.PosX = this.get_posx_E((short)16);
				sketchElements.Top.ColHeight = this.get_colhgt_bm((short)16);
				sketchElements.DiamBottomNozzle.SI = stU_diam;
				sketchElements.DiamTopNozzle.SI = stO_diam;
				sketchElements = null;
			}
		}

		public CInternalVars NextSec()
		{
			if ((sec == checked(maxsec - 1)) & (mLastSec != null))
			{
				return mLastSec;
			}
			if (mNextSec == null)
			{
				mNextSec = new CInternalVars();
				if (!mSection.IsLast())
				{
					mNextSec.Init(mSection.NextSection);
				}
			}
			return mNextSec;
		}

		public CInternalVars PrevSec()
		{
			if ((sec == 2) & (mFirstSec != null))
			{
				return mFirstSec;
			}
			if (mPrevSec == null)
			{
				mPrevSec = new CInternalVars();
				mPrevSec.Init(mSection.PrevSection);
			}
			return mPrevSec;
		}

		public CInternalVars LastSec()
		{
			if ((sec == checked(maxsec - 1)) & (mNextSec != null))
			{
				return mNextSec;
			}
			if (mLastSec == null)
			{
				mLastSec = new CInternalVars();
				mLastSec.Init(mdlSulcolGlobals.gProject.SectionController.Last);
			}
			return mLastSec;
		}

		public CInternalVars FirstSec()
		{
			if ((sec == 2) & (mPrevSec != null))
			{
				return mPrevSec;
			}
			if (mFirstSec == null)
			{
				mFirstSec = new CInternalVars();
				mFirstSec.Init(mdlSulcolGlobals.gProject.SectionController.first);
			}
			return mFirstSec;
		}

		public double GetTotalWeight()
		{
			if (mSection != null)
			{
				if (mSection.IsMixebedBottomSection())
				{
					return GetMixbedWeight();
				}
				return GetSectionWeight();
			}
			return 0.0;
		}

		private double GetMixbedWeight()
		{
			double num = GetSectionWeight();
			CSection prevSection = mSection;
			CInternalVars cInternalVars;
			while (!prevSection.isFirst() & prevSection.Mixed.RawValue)
			{
				prevSection = prevSection.PrevSection;
				cInternalVars = new CInternalVars();
				cInternalVars.Init(prevSection);
				num += cInternalVars.GetSectionWeight();
			}
			double result = num;
			prevSection = null;
			cInternalVars = null;
			return result;
		}

		public double GetSectionWeight()
		{
			double num = hlf;
			double num2 = Math.Pow(diam, 2.0) * Math.PI / 4.0 * hgtf;
			double num3 = num2 * (num / 100.0) * ((roltf + rolbf) / 2.0);
			return weight_vtf + gew_packf + num3 + gew_holdup_vt;
		}
	}
}
