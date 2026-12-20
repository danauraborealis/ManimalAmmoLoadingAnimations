using System.Collections.Generic;
using UnityEngine;

namespace Manimal.LoadAmmoAnim
{
    // Seat transforms in magazine-bone space, measured from the retargeted reference rigs.
    internal sealed partial class ExtendedClips
    {
        private static readonly MagAnimFamily vss10 = new MagAnimFamily
        {
            Key = "vss10", StateSuffix = " ak762_30",
            SeatPos = new Vector3(0.0044852f, 0.0942916f, -0.0227681f),
            SeatRot = new Quaternion(0.0028594f, 3e-07f, -0.0f, 0.9999959f),
            AnimSeatRot = new Quaternion(0.0028352f, 0.0013459f, -0.6072334f, 0.7945173f),
            ShiftTravel = 0.0114213f,
        };

        private static readonly MagAnimFamily vss20 = new MagAnimFamily
        {
            Key = "vss20", StateSuffix = " pmag20",
            SeatPos = new Vector3(0.0044852f, 0.0942916f, -0.0227681f),
            SeatRot = new Quaternion(0.0028594f, 3e-07f, -0.0f, 0.9999959f),
            AnimSeatRot = new Quaternion(0.0028295f, 0.0013863f, -0.6105172f, 0.7919967f),
            ShiftTravel = 0.0114213f,
        };

        private static readonly MagAnimFamily vss30 = new MagAnimFamily
        {
            Key = "vss30", StateSuffix = " ak762_30",
            SeatPos = new Vector3(0.0044852f, 0.0942916f, -0.0227681f),
            SeatRot = new Quaternion(0.0028594f, 3e-07f, -0.0f, 0.9999959f),
            AnimSeatRot = new Quaternion(0.0028282f, 0.0013433f, -0.6105117f, 0.792001f),
            ShiftTravel = 0.0114213f,
        };

        private static readonly MagAnimFamily svd10 = new MagAnimFamily
        {
            Key = "svd10", StateSuffix = " ak762_30",
            SeatPos = new Vector3(0.0067265f, 0.1032911f, -0.0425712f),
            SeatRot = new Quaternion(0.0158528f, 3e-07f, -0.0f, 0.9998743f),
            AnimSeatRot = new Quaternion(0.0110167f, -0.0112772f, 0.7448879f, 0.6670033f),
            ShiftTravel = 0.0143285f,
        };

        private static readonly MagAnimFamily svt10 = new MagAnimFamily
        {
            Key = "svt10", StateSuffix = " ak762_30",
            SeatPos = new Vector3(-0.0050982f, 0.1424613f, 0.0038452f),
            SeatRot = new Quaternion(0.0159691f, 0.0054548f, 0.0002298f, 0.9998576f),
            AnimSeatRot = new Quaternion(0.0151575f, -0.0077238f, 0.7449236f, 0.6669328f),
            ShiftTravel = 0.012281f,
        };

        private static readonly MagAnimFamily mosin10 = new MagAnimFamily
        {
            Key = "mosin10", StateSuffix = " ak762_30",
            SeatPos = new Vector3(-0.0001633f, 0.1160176f, -0.0136275f),
            SeatRot = new Quaternion(0.0290358f, 3e-07f, -0.0f, 0.9995784f),
            AnimSeatRot = new Quaternion(0.0199629f, -0.0209701f, 0.7400673f, 0.6719093f),
            ShiftTravel = 0.0148941f,
        };

        private static readonly MagAnimFamily sj10 = new MagAnimFamily
        {
            Key = "sj10", StateSuffix = " ak45",
            SeatPos = new Vector3(-0.0068221f, 0.1291945f, -0.0146327f),
            SeatRot = new Quaternion(0.029035f, 3e-07f, -0.0f, 0.9995784f),
            AnimSeatRot = new Quaternion(0.0226018f, 0.0184491f, -0.6498684f, 0.7594865f),
            ShiftTravel = 0.0146325f,
        };

        private static readonly MagAnimFamily sj5 = new MagAnimFamily
        {
            Key = "sj5", StateSuffix = " ak45",
            SeatPos = new Vector3(-0.0001633f, 0.1336217f, -0.0127022f),
            SeatRot = new Quaternion(0.024402f, 3e-07f, -0.0f, 0.9997022f),
            AnimSeatRot = new Quaternion(0.0205818f, 0.0136043f, -0.5726488f, 0.8194295f),
            ShiftTravel = 0.0140993f,
        };

        private static readonly MagAnimFamily pp19 = new MagAnimFamily
        {
            Key = "pp19", StateSuffix = " ak545",
            SeatPos = new Vector3(0.0037151f, 0.1136888f, 0.0059121f),
            SeatRot = new Quaternion(0.0227675f, 3e-07f, -0.0f, 0.9997408f),
            AnimSeatRot = new Quaternion(0.0017489f, 0.0220186f, -0.9969914f, 0.0742981f),
            ShiftTravel = 0.00943f,
        };

        private static readonly MagAnimFamily pp19_f5 = new MagAnimFamily
        {
            Key = "pp19_f5", StateSuffix = " ak545",
            SeatPos = new Vector3(0.0037154f, 0.1103814f, 0.0092285f),
            SeatRot = new Quaternion(0.0038494f, 3e-07f, -0.0f, 0.9999926f),
            AnimSeatRot = new Quaternion(0.0004786f, 0.0031482f, -0.9972083f, 0.0746015f),
            ShiftTravel = 0.0092244f,
        };

        private static readonly MagAnimFamily scarl = new MagAnimFamily
        {
            Key = "scarl", StateSuffix = " ak545",
            SeatPos = new Vector3(-0.0041924f, 0.090517f, -0.0252067f),
            SeatRot = new Quaternion(0.029035f, 3e-07f, -0.0f, 0.9995784f),
            AnimSeatRot = new Quaternion(0.0239113f, 0.0168787f, -0.5945013f, 0.8035618f),
            ShiftTravel = 0.0094692f,
        };

        private static readonly MagAnimFamily qbz191 = new MagAnimFamily
        {
            Key = "qbz191", StateSuffix = " pmag20",
            SeatPos = new Vector3(0.0043393f, 0.1038493f, -0.0268072f),
            SeatRot = new Quaternion(0.0166851f, 3e-07f, -0.0f, 0.9998608f),
            AnimSeatRot = new Quaternion(0.0058975f, 0.015067f, -0.9409389f, 0.3381895f),
            ShiftTravel = 0.0109122f,
        };

        private static readonly MagAnimFamily vector45 = new MagAnimFamily
        {
            Key = "vector45", StateSuffix = " ak762_30",
            SeatPos = new Vector3(0.0010696f, 0.125246f, 0.020152f),
            SeatRot = new Quaternion(0.029035f, 3e-07f, -0.0f, 0.9995784f),
            AnimSeatRot = new Quaternion(0.0283833f, -0.0083741f, 0.2960989f, 0.9546987f),
            ShiftTravel = 0.0126535f,
        };

        private static readonly MagAnimFamily mk18 = new MagAnimFamily
        {
            Key = "mk18", StateSuffix = " ak45",
            SeatPos = new Vector3(-0.0063437f, 0.112437f, 0.0233054f),
            SeatRot = new Quaternion(0.029035f, 3e-07f, -0.0f, 0.9995784f),
            AnimSeatRot = new Quaternion(0.0226018f, 0.0184491f, -0.6498684f, 0.7594865f),
            ShiftTravel = 0.0145625f,
        };

        private static readonly MagAnimFamily m82 = new MagAnimFamily
        {
            Key = "m82", StateSuffix = " ak45",
            SeatPos = new Vector3(-0.0065627f, 0.1154131f, -0.0925237f),
            SeatRot = new Quaternion(0.029035f, 3e-07f, -0.0f, 0.9995784f),
            AnimSeatRot = new Quaternion(0.0222436f, 0.0188417f, -0.6637063f, 0.747425f),
            ShiftTravel = 0.020329f,
        };

        private static readonly MagAnimFamily avt15 = new MagAnimFamily
        {
            Key = "avt15", StateSuffix = " ak762_30",
            SeatPos = new Vector3(-0.0050982f, 0.1424613f, 0.0038452f),
            SeatRot = new Quaternion(0.0159691f, 0.0054548f, 0.0002298f, 0.9998576f),
            AnimSeatRot = new Quaternion(0.0151664f, -0.0077074f, 0.7442477f, 0.667687f),
            ShiftTravel = 0.012281f,
        };

        private static readonly MagAnimFamily svd20 = new MagAnimFamily
        {
            Key = "svd20", StateSuffix = " ak762_30",
            SeatPos = new Vector3(0.0067265f, 0.1032911f, -0.0425712f),
            SeatRot = new Quaternion(0.0158528f, 3e-07f, -0.0f, 0.9998743f),
            AnimSeatRot = new Quaternion(0.010927f, -0.0113542f, 0.7496808f, 0.661612f),
            ShiftTravel = 0.0143285f,
        };

        private static readonly MagAnimFamily sv98 = new MagAnimFamily
        {
            Key = "sv98", StateSuffix = " ak762_30",
            SeatPos = new Vector3(0.0060467f, 0.0976547f, -0.0475989f),
            SeatRot = new Quaternion(-0.0100711f, 3e-07f, -0.0f, 0.9999493f),
            AnimSeatRot = new Quaternion(-0.0062246f, 0.0080866f, 0.750017f, 0.6613398f),
            ShiftTravel = 0.0125243f,
        };

        private static readonly MagAnimFamily tkpd10 = new MagAnimFamily
        {
            Key = "tkpd10", StateSuffix = " ak45",
            SeatPos = new Vector3(0.0056891f, 0.1017632f, -0.0426601f),
            SeatRot = new Quaternion(0.0158527f, 3e-07f, -0.0f, 0.9998743f),
            AnimSeatRot = new Quaternion(0.0125844f, 0.009877f, -0.6500552f, 0.7597186f),
            ShiftTravel = 0.01262f,
        };

        private static readonly MagAnimFamily ash10 = new MagAnimFamily
        {
            Key = "ash10", StateSuffix = " ak762_30",
            SeatPos = new Vector3(-0.0067349f, 0.1075852f, -0.0372076f),
            SeatRot = new Quaternion(0.0160903f, 3e-07f, -0.0f, 0.9998705f),
            AnimSeatRot = new Quaternion(0.0111897f, -0.0114452f, 0.7441063f, 0.6678695f),
            ShiftTravel = 0.0144751f,
        };

        private static readonly MagAnimFamily toz2 = new MagAnimFamily
        {
            Key = "toz2", StateSuffix = " ak762_30",
            SeatPos = new Vector3(-0.0001633f, 0.1119569f, 0.0003909f),
            SeatRot = new Quaternion(0.029035f, 3e-07f, -0.0f, 0.9995784f),
            AnimSeatRot = new Quaternion(0.0297213f, 0.0005033f, -0.0159531f, 0.9994308f),
            ShiftTravel = 0.0186355f,
        };

        private static readonly MagAnimFamily toz4 = new MagAnimFamily
        {
            Key = "toz4", StateSuffix = " ak762_30",
            SeatPos = new Vector3(-0.0001633f, 0.1119569f, 0.0003909f),
            SeatRot = new Quaternion(0.029035f, 3e-07f, -0.0f, 0.9995784f),
            AnimSeatRot = new Quaternion(0.0297213f, 0.0005033f, -0.0159531f, 0.9994308f),
            ShiftTravel = 0.0186355f,
        };

        private static readonly MagAnimFamily toz5 = new MagAnimFamily
        {
            Key = "toz5", StateSuffix = " ak762_30",
            SeatPos = new Vector3(-0.0001633f, 0.1119569f, 0.0003909f),
            SeatRot = new Quaternion(0.029035f, 3e-07f, -0.0f, 0.9995784f),
            AnimSeatRot = new Quaternion(0.0297213f, 0.0005033f, -0.0159531f, 0.9994308f),
            ShiftTravel = 0.0186355f,
        };

        private static readonly MagAnimFamily m14_30 = new MagAnimFamily
        {
            Key = "m14_30", StateSuffix = " ak762_30",
            SeatPos = new Vector3(0.0049023f, 0.1561752f, 0.0024027f),
            SeatRot = new Quaternion(0.029035f, 3e-07f, -0.0f, 0.9995784f),
            AnimSeatRot = new Quaternion(0.0240682f, 0.0166765f, -0.587289f, 0.8088475f),
            ShiftTravel = 0.0123172f,
        };

        private static readonly Dictionary<string, MagAnimFamily> ByTemplate = new Dictionary<string, MagAnimFamily>
        {
            ["5addcce35acfc4001a5fc635"] = m14_30, // M14 7.62x51 30-round magazine
            ["5a38ee51c4a282000c5a955c"] = toz2, // TOZ-106 20ga 2-round magazine
            ["5a38ed75c4a28232996e40c6"] = toz4, // TOZ-106 20ga 4-round magazine
            ["5c6161fb2e221600113fbde5"] = toz5, // TOZ-106 20ga 5-round magazine
            ["57838f0b2459774a256959b2"] = vss10, // VSS/VAL 9x39 6L24 10-round magazine
            ["57838f9f2459774a150289a0"] = vss20, // VSS/VAL 9x39 6L25 20-round magazine (Plum)
            ["6450ec2e7da7133e5a09ca96"] = vss20, // 9A-91 9x39 20-round magazine
            ["5a9e81fba2750c00164f6b11"] = vss30, // VSS/VAL 9x39 SR3M.130 30-round magazine
            ["65118f531b90b4fc77015083"] = vss30, // VSS/VAL 9x39 30-round magazine
            ["5c471c442e221602b542a6f8"] = svd10, // SVD 7.62x54R 10-round magazine
            ["5c88f24b2e22160bc12c69a6"] = svd20, // SVD 7.62x54R 20-round magazine
            ["6422e1ea3c0f06190302161a"] = svt10, // SVT-40 7.62x54R 10-round magazine
            ["641074a07fd350b98c0b3f96"] = avt15, // AVT-40 7.62x54R 15-round magazine
            ["5bae13ded4351e44f824bf38"] = mosin10, // Mosin Rifle 7.62x54R ProMag Archangel OPFOR 10-round magazine
            ["559ba5b34bdc2d1f1a8b4582"] = sv98, // SV-98 7.62x54R 10-round magazine
            ["68aef9bf4efeccb5220d25c6"] = tkpd10, // TKPD 9.3x64 10-round magazine
            // Both ASh-12 bodies use the same upper grip and feed geometry.
            ["5caf1041ae92157c28402e3f"] = ash10, // ASh-12 12.7x55 10-round magazine
            ["5caf1109ae9215753c44119f"] = ash10, // ASh-12 12.7x55 20-round magazine
            ["67d418d0ffb910d21f04720e"] = m82, // M82A1 / AK-50 .50 BMG 10-round magazine
            ["628120fd5631d45211793c9f"] = sj10, // AI AXMC .338 LM 10-round magazine
            ["5fc23426900b1d5091531e15"] = mk18, // Mk-18 .338 LM 10-round magazine
            ["673cbdfad0453ba50c0f76d6"] = sj5, // Sako TRG M10 .338 LM 8-round magazine
            ["599860ac86f77436b225ed1a"] = pp19, // PP-19-01 Vityaz 9x19 30-round magazine
            ["5998529a86f774647f44f421"] = pp19, // Saiga-9 9x19 sb.7 10-round magazine
            ["5c0673fb0db8340023300271"] = pp19, // PP-19-01 Vityaz 9x19 PUFGUN SG-919 20 20-round magazine
            ["5c0672ed0db834001b7353f3"] = pp19, // PP-19-01 Vityaz 9x19 PUFGUN SG-919 30 30-round magazine
            ["6749c40822a2740bb408d066"] = pp19_f5, // PP-19-01 9x19 F5 MFG 50-round drum magazine
            ["61840bedd92c473c77021635"] = scarl, // FN SCAR-L 5.56x45 30-round magazine
            ["61840d85568c120fdd2962a5"] = scarl, // FN SCAR-L 5.56x45 30-round magazine (FDE)
            ["69f9ec5a7596e93e340c0a1e"] = qbz191, // QBZ-191 5.8x42 30-round magazine
            ["5fb651dc85f90547f674b6f4"] = vector45, // Glock .45 ACP KRISS G30 MagEx 30-round magazine
        };
    }
}
