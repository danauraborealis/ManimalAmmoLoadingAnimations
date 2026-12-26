using System.Collections.Generic;
using UnityEngine;

namespace Manimal.LoadAmmoAnim
{
    // bsgs own loading sets, and which magazine plays which. retail gets that number from its backend, so the
    // table is ours: matched by round and body shape. seats are measured off the baked clips.
    internal static class BsgClipData
    {
        private static readonly MagAnimFamily stanag = new MagAnimFamily
        {
            Key = "stanag", StateSuffix = " ak545",
            SeatPos = new Vector3(-0.0040481f, 0.092259f, -0.025293f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.9995783f),
            AnimSeatRot = new Quaternion(0.02904f, 0f, 0f, 0.9995785f),
            ShiftTravel = 0.0095148f,
            Lateral = Vector3.right,
        };

        private static readonly MagAnimFamily d60 = new MagAnimFamily
        {
            Key = "d60", StateSuffix = " ak545",
            SeatPos = new Vector3(-0.0040481f, 0.092259f, -0.025293f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.9995783f),
            AnimSeatRot = new Quaternion(0.02904f, 0f, 0f, 0.9995785f),
            ShiftTravel = 0.0094851f,
            Lateral = Vector3.right,
        };

        private static readonly MagAnimFamily sf60 = new MagAnimFamily
        {
            Key = "sf60", StateSuffix = " ak545",
            SeatPos = new Vector3(-0.0040481f, 0.092259f, -0.025293f),
            SeatRot = new Quaternion(0.0290399f, 0f, 0f, 0.9995783f),
            AnimSeatRot = new Quaternion(0.02904f, 0f, 0f, 0.9995785f),
            ShiftTravel = 0.0096627f,
            Lateral = Vector3.right,
        };

        private static readonly MagAnimFamily cmag = new MagAnimFamily
        {
            Key = "cmag", StateSuffix = " ak545",
            SeatPos = new Vector3(-0.0040481f, 0.092259f, -0.025293f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.9995783f),
            AnimSeatRot = new Quaternion(0.02904f, 0f, 0f, 0.9995785f),
            ShiftTravel = 0.0095287f,
            Lateral = Vector3.right,
        };

        private static readonly MagAnimFamily p90 = new MagAnimFamily
        {
            Key = "p90", StateSuffix = " ak545",
            SeatPos = new Vector3(0.0040794f, 0.096074f, -0.0230351f),
            SeatRot = new Quaternion(0.0833475f, 0f, 0f, 0.9965205f),
            AnimSeatRot = new Quaternion(0f, 0.0162958f, 0.9998675f, -0.0000002f),
            ShiftTravel = 0.0230124f,
            Lateral = Vector3.right,
        };

        private static readonly MagAnimFamily m82 = new MagAnimFamily
        {
            Key = "m82", StateSuffix = " ak545",
            SeatPos = new Vector3(0.0013423f, 0.092259f, -0.025293f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.9995783f),
            AnimSeatRot = new Quaternion(0.0711736f, 0f, 0f, 0.9974643f),
            ShiftTravel = 0.020329f,
            Lateral = Vector3.right,
        };

        private static readonly MagAnimFamily glock = new MagAnimFamily
        {
            Key = "glock", StateSuffix = " ak545",
            SeatPos = new Vector3(-0.0033515f, 0.0828773f, -0.024052f),
            SeatRot = new Quaternion(0.0146864f, 0f, 0f, 0.9998921f),
            AnimSeatRot = new Quaternion(0.0388855f, 0f, 0f, 0.999244f),
            ShiftTravel = 0.0097428f,
            Lateral = Vector3.right,
        };

        private static readonly MagAnimFamily ar10 = new MagAnimFamily
        {
            Key = "ar10", StateSuffix = " ak545",
            SeatPos = new Vector3(-0.0040481f, 0.092259f, -0.025293f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.9995783f),
            AnimSeatRot = new Quaternion(0.02904f, 0f, 0f, 0.9995785f),
            ShiftTravel = 0.0124182f,
            Lateral = Vector3.right,
        };

        private static readonly MagAnimFamily mp9 = new MagAnimFamily
        {
            Key = "mp9", StateSuffix = " ak545",
            SeatPos = new Vector3(-0.0033515f, 0.0828773f, -0.024052f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.9995783f),
            AnimSeatRot = new Quaternion(0.0388855f, 0f, 0f, 0.999244f),
            ShiftTravel = 0.0095228f,
            Lateral = Vector3.right,
        };

        private static readonly MagAnimFamily x25 = new MagAnimFamily
        {
            Key = "x25", StateSuffix = " ak545",
            SeatPos = new Vector3(0.0027774f, 0.092259f, -0.025293f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.9995783f),
            AnimSeatRot = new Quaternion(0.02904f, 0f, 0f, 0.9995785f),
            ShiftTravel = 0.0114378f,
            Lateral = Vector3.right,
        };

        private static readonly MagAnimFamily ppsh = new MagAnimFamily
        {
            Key = "ppsh", StateSuffix = " ak545",
            SeatPos = new Vector3(-0.0033515f, 0.0828773f, -0.024052f),
            SeatRot = new Quaternion(-0.0005203f, 0f, 0f, 0.9999999f),
            AnimSeatRot = new Quaternion(0.0388855f, 0f, 0f, 0.999244f),
            ShiftTravel = 0.0094763f,
            Lateral = Vector3.right,
        };

        private static readonly MagAnimFamily ak = new MagAnimFamily
        {
            Key = "ak", StateSuffix = " ak545",
            SeatPos = new Vector3(-0.0040481f, 0.092259f, -0.025293f),
            SeatRot = new Quaternion(-0.0005203f, 0f, 0f, 0.9999999f),
            AnimSeatRot = new Quaternion(0.02904f, 0f, 0f, 0.9995785f),
            ShiftTravel = 0.0093954f,
            Lateral = Vector3.right,
        };

        private static readonly MagAnimFamily ak60 = new MagAnimFamily
        {
            Key = "ak60", StateSuffix = " ak545",
            SeatPos = new Vector3(-0.0040481f, 0.092259f, -0.025293f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.9995783f),
            AnimSeatRot = new Quaternion(0.02904f, 0f, 0f, 0.9995785f),
            ShiftTravel = 0.0094072f,
            Lateral = Vector3.right,
        };

        private static readonly MagAnimFamily akrpk = new MagAnimFamily
        {
            Key = "akrpk", StateSuffix = " ak545",
            SeatPos = new Vector3(-0.0040481f, 0.092259f, -0.025293f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.9995783f),
            AnimSeatRot = new Quaternion(0.02904f, 0f, 0f, 0.9995785f),
            ShiftTravel = 0.0097509f,
            Lateral = Vector3.right,
        };

        private static readonly MagAnimFamily aka16 = new MagAnimFamily
        {
            Key = "aka16", StateSuffix = " ak545",
            SeatPos = new Vector3(-0.0040481f, 0.092259f, -0.025293f),
            SeatRot = new Quaternion(0.0160939f, 0f, 0f, 0.9998705f),
            AnimSeatRot = new Quaternion(0.02904f, 0f, 0f, 0.9995785f),
            ShiftTravel = 0.0113151f,
            Lateral = Vector3.right,
        };

        private static readonly MagAnimFamily saiga = new MagAnimFamily
        {
            Key = "saiga", StateSuffix = " ak545",
            SeatPos = new Vector3(0.0013423f, 0.092259f, -0.025293f),
            SeatRot = new Quaternion(-0.0131404f, 0f, 0f, 0.9999137f),
            AnimSeatRot = new Quaternion(0.0711736f, 0f, 0f, 0.9974643f),
            ShiftTravel = 0.0201434f,
            Lateral = Vector3.right,
        };

        private static readonly MagAnimFamily saigadrum = new MagAnimFamily
        {
            Key = "saigadrum", StateSuffix = " ak545",
            SeatPos = new Vector3(0.0013423f, 0.092259f, -0.025293f),
            SeatRot = new Quaternion(-0.0905342f, 0.0000003f, -0.0000004f, 0.9958933f),
            AnimSeatRot = new Quaternion(0.0711736f, 0f, 0f, 0.9974643f),
            ShiftTravel = 0.0182087f,
            Lateral = Vector3.right,
        };

        private static readonly MagAnimFamily powermag = new MagAnimFamily
        {
            Key = "powermag", StateSuffix = " ak545",
            SeatPos = new Vector3(0.0013423f, 0.092259f, -0.025293f),
            SeatRot = new Quaternion(-0.0712871f, 0f, 0f, 0.9974558f),
            AnimSeatRot = new Quaternion(0.0711736f, 0f, 0f, 0.9974643f),
            ShiftTravel = 0.0209034f,
            Lateral = Vector3.right,
        };

        private static readonly MagAnimFamily xfal = new MagAnimFamily
        {
            Key = "xfal", StateSuffix = " ak545",
            SeatPos = new Vector3(0.0027774f, 0.092259f, -0.025293f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.9995783f),
            AnimSeatRot = new Quaternion(0.02904f, 0f, 0f, 0.9995785f),
            ShiftTravel = 0.0125824f,
            Lateral = Vector3.right,
        };

        private static readonly MagAnimFamily mp5drum = new MagAnimFamily
        {
            Key = "mp5drum", StateSuffix = " ak545",
            SeatPos = new Vector3(-0.0033515f, 0.0828773f, -0.024052f),
            SeatRot = new Quaternion(-0.0498611f, 0f, 0f, 0.9987562f),
            AnimSeatRot = new Quaternion(0.0388855f, 0f, 0f, 0.999244f),
            ShiftTravel = 0.00985f,
            Lateral = Vector3.right,
        };

        private static readonly MagAnimFamily x47 = new MagAnimFamily
        {
            Key = "x47", StateSuffix = " ak545",
            SeatPos = new Vector3(-0.0040481f, 0.092259f, -0.025293f),
            SeatRot = new Quaternion(-0.0009078f, 0f, 0f, 0.9999996f),
            AnimSeatRot = new Quaternion(0.02904f, 0f, 0f, 0.9995785f),
            ShiftTravel = 0.0109783f,
            Lateral = Vector3.right,
        };

        internal static readonly Dictionary<string, MagAnimFamily> ByTemplate = new Dictionary<string, MagAnimFamily>
        {
            ["630e1adbbd357927e4007c09"] = stanag, // aug_steyr_std_556x45_10
            ["62e7c98b550c8218d602cbb4"] = stanag, // aug_steyr_std_556x45_30
            ["630e295c984633f1fb0e7c30"] = stanag, // aug_steyr_std_556x45_42
            ["62307b7b10d2321fa8741921"] = stanag, // g36_hk_std_556x45_30
            ["55d4887d4bdc2d962f8b4570"] = stanag, // stanag_colt_ar15_std_556x45_30
            ["61840bedd92c473c77021635"] = stanag, // stanag_fn_mk16_std_556x45_30
            ["61840d85568c120fdd2962a5"] = stanag, // stanag_fn_mk16_std_556x45_30_fde
            ["5c05413a0db834001c390617"] = stanag, // stanag_hk_416_steel_maritime_556x45_30
            ["5c6d450c2e221600114c997d"] = stanag, // stanag_hk_gen_2_pm_556x45_30
            ["5c6d42cb2e2216000e69d7d1"] = stanag, // stanag_hk_polymer_mag_556x45_30
            ["5aaa5e60e5b5b000140293d6"] = stanag, // stanag_magpul_pmag_gen_m3_556x45_10
            ["5448c1d04bdc2dff2f8b4569"] = stanag, // stanag_magpul_pmag_gen_m3_556x45_20
            ["5aaa5dfee5b5b000140293d3"] = stanag, // stanag_magpul_pmag_gen_m3_556x45_30
            ["5d1340b3d7ad1a0b52682ed7"] = stanag, // stanag_magpul_pmag_gen_m3_556x45_30_fde
            ["544a378f4bdc2d30388b4567"] = stanag, // stanag_magpul_pmag_gen_m3_556x45_40
            ["5d1340bdd7ad1a0e8d245aab"] = stanag, // stanag_magpul_pmag_gen_m3_556x45_40_fde
            ["55802d5f4bdc2dac148b458e"] = stanag, // stanag_magpul_pmag_gen_m3_window_556x45_30
            ["5d1340cad7ad1a0b0b249869"] = stanag, // stanag_magpul_pmag_gen_m3_window_556x45_30_fde
            ["5c6d46132e221601da357d56"] = stanag, // stanag_troy_battlemag_556x45_30
            ["5de653abf76fdc1ce94a5a2a"] = stanag, // vpo215_molot_vpo_215_366tkm_4
            ["69f9ec5a7596e93e340c0a1e"] = stanag, // qbz-191, from another mod
            ["59c1383d86f774290a37e0ca"] = d60, // stanag_magpul_pmag_d-60_556x45_60
            ["5c6592372e221600133e47d7"] = sf60, // stanag_surefire_mag5_556x45_100
            ["544a37c44bdc2d25388b4567"] = sf60, // stanag_surefire_mag5_556x45_60
            ["6761765f1f08ed5e8800b7a6"] = cmag, // stanag_beta_c_mag_556x45_100
            ["5cc70093e4a949033c734312"] = p90, // p90_fn_p90_std_57x28_50
            ["5caf1041ae92157c28402e3f"] = m82, // ash12_ckib_ash12_std_127x55_10
            ["5caf1109ae9215753c44119f"] = m82, // ash12_ckib_ash12_std_127x55_20
            ["67d418d0ffb910d21f04720e"] = m82, // m82_barrett_m82a1_127x99_10
            ["5d3eb5eca4b9363b1f22f8e4"] = glock, // 57_fn_five_seven_std_57x28_20
            ["5a17fb03fcdbcbcae668728f"] = glock, // aps_molot_aps_apb_std_9x18pm_20
            ["669fa435803b94fb5d0e3a76"] = glock, // deagle_magnum_research_l5_std_9x33r_9
            ["668fe5c5f35310705d02b696"] = glock, // deagle_magnum_research_std_127x33_7
            ["5fb651b52b1b027b1f50bcff"] = glock, // glock_glock_21_std_1143x23_13
            ["630769c4962d0247b029dc60"] = glock, // glock_glock_big_stick_9x19_24_fde
            ["630767c37d50ff5e8a1ea71a"] = glock, // glock_glock_big_stick_9x19_31_fde
            ["5a7ad2e851dfba0016153692"] = glock, // glock_glock_big_stick_9x19_33
            ["5a718b548dc32e000d46d262"] = glock, // glock_glock_std_9x19_17
            ["63076701a987397c0816d21b"] = glock, // glock_glock_w_pad_9x19_19_fde
            ["671d8ac8a3e45c1f59082799"] = glock, // glock_glock_w_pad_9x19_999_fde_Infected
            ["5fb651dc85f90547f674b6f4"] = glock, // glock_kriss_magex_g30_1143x23_30
            ["5a718da68dc32e000d46d264"] = glock, // glock_magpul_pmag_21_gl9_9x19_21
            ["5a718f958dc32e00094b97e7"] = glock, // glock_sgmt_glock_drum_50_9x19_50
            ["5e81c4ca763d9f754677befa"] = glock, // m1911_colt_m1911a1_std_1143x23_7
            ["5f3e77b26cda304dcc634057"] = glock, // m1911_colt_m45a1_std_1143x23_7
            ["671d8b38b769f0d88c0950f8"] = glock, // m1911_colt_m45a1_std_1143x23_999_infected
            ["5ef3448ab37dfd6af863525c"] = glock, // m1911_mec_gar_extended_1143x23_11
            ["676176b762e0497044079f49"] = glock, // m9_beretta_92_cx4_9x19_30
            ["5cadc2e0ae9215051e1c21e7"] = glock, // m9_beretta_m9a3_std_9x19_17
            ["576a5ed62459771e9c2096cb"] = glock, // mp443_izhmeh_std_9x19_18
            ["671d8617a3e45c1f5908278c"] = glock, // mp443_izhmeh_std_9x19_999_infectedMagazin
            ["5c920e902e221644f31c3c99"] = glock, // p226_sig_extended_mag_9x19_20
            ["56d59948d2720bb7418b4582"] = glock, // p226_sig_std_9x19_15
            ["602286df23506e50807090c6"] = glock, // pl15_izhmash_pl15_std_9x19_16
            ["55d485be4bdc2d962f8b456f"] = glock, // pm_custom_9x18pm_84
            ["5448c12b4bdc2d02308b456f"] = glock, // pm_izhmeh_9x18pm_8
            ["670e8eab8c1bb0e5a7075acf"] = glock, // pm_izhmeh_9x18pm_999_infectedMagazin
            ["59f99a7d86f7745b134aa97b"] = glock, // sr1mp_tochmash_std_9x21_18
            ["571a29dc2459771fb2755a6a"] = glock, // tt_toz_std_762x25tt_8
            ["671d85439ae8365d69117ba6"] = glock, // tt_toz_std_762x25tt_999_infectedMagazin
            ["6193d338de3cdf1d2614a6fc"] = glock, // usp_hk_usp_1143x23_12
            ["6193d3149fb0c665d5490e32"] = glock, // usp_hk_usp_tactical_1143x23_12
            ["671d8b8c0959c721a50ca838"] = glock, // usp_hk_usp_tactical_1143x23_999_infected
            ["617130016c780c1e710c9a24"] = ar10, // 417_hk_417_std_762x51_10
            ["617131a4568c120fdd29482d"] = ar10, // 417_hk_417_std_762x51_20
            ["5df8f535bb49d91fb446d6b0"] = ar10, // ar10_kac_steel_762x51_10
            ["5df8f541c41b2312ea3335e3"] = ar10, // ar10_kac_steel_762x51_20
            ["65293c38fc460e50a509cb25"] = ar10, // ar10_lancer_l7_awm_762x51_20
            ["65293c7a17e14363030ad308"] = ar10, // ar10_lancer_l7_awm_762x51_25
            ["5a3501acc4a282000d72293a"] = ar10, // ar10_magpul_pmag_sr_gen_3_762x51_20
            ["628120f210e26c1f344e6558"] = ar10, // ax_accuracy_international_ax_762x51_10_pb
            ["628120fd5631d45211793c9f"] = ar10, // ax_accuracy_international_ax_86x70_10_pb
            ["5888988e24597752fe43a6fa"] = ar10, // dvl-10_lobaev_308_10
            ["5b7bef1e5acfc43d82528402"] = ar10, // fal_ds_arms_fal_sa58_762x51_10
            ["5b099ac65acfc400186331e1"] = ar10, // fal_ds_arms_fal_sa58_762x51_20
            ["5b7bef5d5acfc43bca7067a3"] = ar10, // fal_ds_arms_fal_sa58_762x51_30
            ["5b7c2d1d5acfc43d1028532a"] = ar10, // fal_mmw_fal_sa58_762x51_20
            ["5b7d37845acfc400170e2f87"] = ar10, // fal_sarco_fal_l1a1_orig_762x51_30
            ["64b9e2037fdfb81df81e3c25"] = ar10, // m14_springfield_armory_762x51_10
            ["5aaf8a0be5b5b00015693243"] = ar10, // m14_springfield_armory_762x51_20
            ["5addcce35acfc4001a5fc635"] = ar10, // m14_triple_k_m14_magazine_762x51_30
            ["5d25a6538abbc306c62e630d"] = ar10, // m700_ai_aics_762x51_10
            ["5d25a4a98abbc30b917421a4"] = ar10, // m700_ai_aics_762x51_5
            ["5d25a7b88abbc3054f3e60bc"] = ar10, // m700_magpul_pmag_762_ac_762x51_10
            ["5ce69cbad7f00c00b61c5098"] = ar10, // m700_magpul_pmag_762_ac_762x51_5
            ["5d25a6a48abbc306c62e6310"] = ar10, // m700_mdt_aics_762x51_12
            ["5d25af8f8abbc3055079fec5"] = ar10, // m700_promag_aa70_762x51_10
            ["5cf12a15d7f00c05464b293f"] = ar10, // m700_promag_aa70_762x51_20
            ["5bfeaa0f0db834001b734927"] = ar10, // m700_wyatt_762x51_10
            ["5bfea7ad0db834001c38f1ee"] = ar10, // m700_wyatt_762x51_5
            ["618168dc8004cc50514c34fc"] = ar10, // mk17_fn_mk17_std_762x51_20
            ["6183d53f1cb55961fa0fdcda"] = ar10, // mk17_fn_mk17_std_762x51_20_fde
            ["5fc23426900b1d5091531e15"] = ar10, // mk18_sword_mjolnir_std_86x70_10
            ["5bae13ded4351e44f824bf38"] = ar10, // mosin_promag_opfor_mag_762x54_10
            ["559ba5b34bdc2d1f1a8b4582"] = ar10, // sv98_izhmash_sv98_std_762x54r_10
            ["5c471c442e221602b542a6f8"] = ar10, // svd_izhmash_svd_std_762x54_10
            ["5c88f24b2e22160bc12c69a6"] = ar10, // svd_izhmash_svd_std_762x54_20
            ["6422e1ea3c0f06190302161a"] = ar10, // svt40_toz_svt40_std_762x54r_10
            ["641074a07fd350b98c0b3f96"] = ar10, // svt40_toz_svt40_std_762x54r_15
            ["5df25b6c0b92095fd441e4cf"] = ar10, // t5000_orsis_t5000_std_5_762x51
            ["673cbdfad0453ba50c0f76d6"] = ar10, // trg_sako_trg_m10_86x70_8
            ["5c503ad32e2216398b5aada2"] = ar10, // vepr_molot_308_win_std_762x51_10
            ["5c503ac82e221602b21d6e9a"] = ar10, // vepr_molot_308_win_std_762x51_5
            ["68aef9bf4efeccb5220d25c6"] = ar10, // tkpd 9.3x64, from another mod
            ["5d2f213448f0355009199284"] = mp9, // mp5_hk_kurtz_std_9x19_20
            ["5926c3b286f774640d189b6b"] = mp9, // mp5_hk_std_curved_9x19_30
            ["5ba264f6d4351e0034777d52"] = mp9, // mp7_hk_std_46x30_20
            ["5ba2657ed4351e0035628ff2"] = mp9, // mp7_hk_std_46x30_30
            ["5ba26586d4351e44f824b340"] = mp9, // mp7_hk_std_46x30_40
            ["5de8e8dafd6b4e6e2276dc32"] = mp9, // mp9_bt_mp9_std_9x19_15
            ["5de8ea8ffd6b4e6e2276dc35"] = mp9, // mp9_bt_mp9_std_9x19_20
            ["5de8eaadbbaf010b10528a6d"] = mp9, // mp9_bt_mp9_std_9x19_25
            ["5de8eac42a78646d96665d91"] = mp9, // mp9_bt_mp9_std_9x19_30
            ["5c5db6552e2216001026119d"] = mp9, // mpx_sig_mag_std_9x19_20
            ["5894a05586f774094708ef75"] = mp9, // mpx_sig_mpx_std_9x19_30
            ["5c5db6652e221600113fba51"] = mp9, // mpx_tti_sig_mag_w_base_pad_9x19_41
            ["5998529a86f774647f44f421"] = mp9, // pp-19-01_izhmash_izh-9x19_sb7_9x19_10
            ["599860ac86f77436b225ed1a"] = mp9, // pp-19-01_izhmash_vityaz_std_9x19_30
            ["5c0673fb0db8340023300271"] = mp9, // pp-19-01_pufgun_mag_sg-919_20_9x19_20
            ["5c0672ed0db834001b7353f3"] = mp9, // pp-19-01_pufgun_mag_sg-919_30_9x19_30
            ["57d14e1724597714010c3f4b"] = mp9, // pp-91_zmz_pp-91_std_9x18pm_20
            ["57d1519e24597714373db79d"] = mp9, // pp-91_zmz_pp-91_std_9x18pm_30
            ["5ea034eb5aad6446a939737b"] = mp9, // ppsh_zis_std_762x25_35
            ["633a98eab8b0506e48497c1a"] = mp9, // sr2m_tochmash_9x21_20
            ["62e153bcdb1a5c41971c1b5b"] = mp9, // sr2m_tochmash_9x21_30
            ["5fc3e466187fea44d52eda90"] = mp9, // ump_hk_ump_1143x23_25
            ["66992713ae08c5c29e0c4f97"] = mp9, // uzi_iwi_9x19_20
            ["6699271b9950f5f4cd060299"] = mp9, // uzi_iwi_9x19_25
            ["669927203c4fda6471005cbe"] = mp9, // uzi_iwi_9x19_32
            ["66992725ae08c5c29e0c4f9a"] = mp9, // uzi_iwi_9x19_40
            ["6699272a3c4fda6471005cc1"] = mp9, // uzi_iwi_9x19_50
            ["668031ffe3e7eb26e8004cdd"] = mp9, // uzi_pro_iwi_uzi_pro_9x19_20
            ["66866f4ec3d473265104f381"] = mp9, // uzi_pro_iwi_uzi_pro_9x19_25
            ["66866f622a2296a8d9099639"] = mp9, // uzi_pro_iwi_uzi_pro_9x19_32
            ["6761770e48fa5c377e06fc3c"] = x25, // ar10_x_products_x_25_drum_762x51_50
            ["5addccf45acfc400185c2989"] = x25, // m14_x_products_drum_magazine_m14_762x51_50
            ["5ea034f65aad6446a939737e"] = ppsh, // ppsh_zis_std_762x25_71
            ["6450ec2e7da7133e5a09ca96"] = ak, // 9a91_kbp_9a91_std_9x39_20
            ["64b9e265c94d0d15c5027e35"] = ak, // ak74_deltatech_saiga_mk_545_20_545x39_20
            ["564ca9df4bdc2d35148b4569"] = ak, // ak74_izhmash_6L18_545x39_45
            ["564ca99c4bdc2d16268b4589"] = ak, // ak74_izhmash_6L20_545x39_30
            ["55d480c04bdc2d1d4e8b456a"] = ak, // ak74_izhmash_6L23_545x39_30
            ["5cbdaf89ae9215000e5b9c94"] = ak, // ak74_izhmash_6L23_plum_545x39_30
            ["55d481904bdc2d8c2f8b456a"] = ak, // ak74_izhmash_6L26_545x39_45
            ["55d4837c4bdc2d1d4e8b456c"] = ak, // ak74_izhmash_saiga_545_std_545x39_10
            ["5aaa4194e5b5b055d06310a5"] = ak, // ak74_magpul_pmag_30_ak74_gen_m3_545x39_30
            ["5c0548ae0db834001966a3c2"] = ak, // ak_arsenal_cwp_mag_556x45_30
            ["59e5d83b86f7745aed03d262"] = ak, // ak_custom_sawed_off_762x39_10
            ["6272874a6c47bd74f92e2087"] = ak, // ak_fab_defense_ultimag_ak_30r_762x39_30
            ["5a01c29586f77474660c694c"] = ak, // ak_izhmash_6L10_762x39_30
            ["5ac66c5d5acfc4001718d314"] = ak, // ak_izhmash_6L29_556x45_30
            ["5ac66bea5acfc43b321d4aec"] = ak, // ak_izhmash_ak103_std_762x39_30
            ["649ec30cb013f04a700e60fb"] = ak, // ak_izhmash_ak12_early_type_545x39_30
            ["5bed61680db834001d2c45ab"] = ak, // ak_izhmash_ak12_std_545x39_30
            ["59d625f086f774661516605d"] = ak, // ak_izhmash_ak_std_55_762x39_30
            ["5b1fd4e35acfc40018633c39"] = ak, // ak_izhmash_akms_aluminium_762x39_10
            ["5a0060fc86f7745793204432"] = ak, // ak_izhmash_akms_aluminium_762x39_30
            ["59e5f5a486f7746c530b3ce2"] = ak, // ak_izhmash_rpk_std_61_sector_762x39_40
            ["5b1fb3e15acfc4001637f068"] = ak, // ak_izhmash_rpk_std_bakelite_762x39_40
            ["64b9cf0ac12b9c38db26923a"] = ak, // ak_magpul_pmag_20_ak_akm_gen_m3_762x39_20
            ["59d6272486f77466146386ff"] = ak, // ak_magpul_pmag_30_ak_akm_gen_m3_762x39_30
            ["5e21a3c67e40bd02257a008a"] = ak, // ak_magpul_pmag_30_ak_akm_gen_m3_762x39_30_banana
            ["6764139c44b3c96e7b0e2f7b"] = ak, // ak_molot_mag_223_556x45_45
            ["59fafc5086f7740dbe19f6c3"] = ak, // ak_us_palm_ak30_762x39_blk
            ["59fafc9386f774067d462453"] = ak, // ak_us_palm_ak30_762x39_fde
            ["5c5970672e221602b21d7855"] = ak, // sks_promag_aalvx35_762x39_35
            ["587df583245977373c4f1129"] = ak, // sks_tapco_mag6610_762x39_20
            ["57838f0b2459774a256959b2"] = ak, // vss_tochmash_6L24_9x39_10
            ["57838f9f2459774a150289a0"] = ak, // vss_tochmash_6L25_9x39_20
            ["5a9e81fba2750c00164f6b11"] = ak, // vss_tochmash_sr3m130_9x39_30
            ["65118f531b90b4fc77015083"] = ak, // vss_tochmash_vss_val_9x39_30
            ["55d482194bdc2d1d4e8b456b"] = ak60, // ak74_izhmash_6L31_545x39_60
            ["5bed625c0db834001c062946"] = akrpk, // ak_izhmash_rpk16_drum_545x39_95
            ["5cbdc23eae9215001136a407"] = akrpk, // ak_molot_rpk_drum_762x39_75
            ["61695095d92c473c7702147a"] = akrpk, // sks_kci_drum_762x39_75
            ["5c6175362e221600133e3b94"] = aka16, // ak_promag_ak_a_16_drum_762x39_73
            ["66ffaab91f7492c901027bb8"] = saiga, // aa12_mps_aa12_box_mag_12g_8
            ["57616a9e2459773c7a400234"] = saiga, // saiga12_izhmash_Sb5_12x76_5
            ["5a966f51a2750c00156aacf6"] = saiga, // saiga12_pro_mag_sai_02_12x76_10
            ["5a38ee51c4a282000c5a955c"] = saiga, // toz-106_mc_20-01_sb3_20x70_2
            ["5a38ed75c4a28232996e40c6"] = saiga, // toz-106_mc_20-01_sb3_20x70_4
            ["5c6161fb2e221600113fbde5"] = saiga, // toz-106_mc_20-01_sb3_20x70_5
            ["6709133fa532466d5403fb7c"] = saigadrum, // aa12_mps_aa12_drum_mag_12g_20
            ["674fe8f6f34d761ab8020cc8"] = saigadrum, // saiga12_md_arms_saiga_drum_12g_20
            ["5cf8f3b0d7f00c00217872ef"] = powermag, // saiga12_maxrounds_powermag_20_12x76_20
            ["5b7bef9c5acfc43d102852ec"] = xfal, // fal_x_products_x_fal_762x51_50
            ["5a351711c4a282000b1521a4"] = mp5drum, // mp5_x_products_x_5_9x19_50
            ["5c5db6742e2216000f1b2852"] = mp5drum, // mpx_f5_mpx_drum_9x19_50
            ["6749c40822a2740bb408d066"] = mp5drum, // pp-19-01_f5mfg_kr9_drum_mag_9x19_50
            ["676176a162e0497044079f46"] = mp5drum, // uzi_beta_c_mag_9x19_100
            ["5cfe8010d7ad1a59283b14c6"] = x47, // ak_x_products_x_47_drum_762x39_50
        };

        internal static MagAnimFamily Get(string id) =>
            id != null && ByTemplate.TryGetValue(id, out var family) ? family : stanag;
    }
}
