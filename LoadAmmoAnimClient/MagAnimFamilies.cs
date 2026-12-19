using System.Collections.Generic;
using UnityEngine;

namespace Manimal.LoadAmmoAnim
{
    // one entry per clip set in the bundle, and which magazines play it. written by gen_families.py from the
    // unity pose dumps: the seat is where each set leaves the round, measured against its reference magazine.
    internal sealed partial class MagAnimFamily
    {
        public static readonly MagAnimFamily Stanag556 = new MagAnimFamily
        {
            Key = "stanag556",
            StateSuffix = "",
            SeatPos = new Vector3(-0.00403f, 0.09227f, -0.02527f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.02939f, -0.0042f, 0.14921f, 0.98836f),
            ShiftTravel = 0.00951f,
        };

        public static readonly MagAnimFamily Ak545 = new MagAnimFamily
        {
            Key = "ak545",
            StateSuffix = " ak545",
            SeatPos = new Vector3(0.00343f, 0.10285f, -0.02459f),
            SeatRot = new Quaternion(-0.00053f, 0f, 0f, 1f),
            AnimSeatRot = new Quaternion(0.00018f, 0.00009f, 0.08475f, 0.9964f),
            ShiftTravel = 0.00945f,
        };

        public static readonly MagAnimFamily Stanag10 = new MagAnimFamily
        {
            Key = "stanag10",
            StateSuffix = " stanag10",
            SeatPos = new Vector3(-0.00403f, 0.09136f, -0.02532f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.02938f, -0.00424f, 0.15056f, 0.98816f),
            ShiftTravel = 0.00951f,
        };

        public static readonly MagAnimFamily Pmag20 = new MagAnimFamily
        {
            Key = "pmag20",
            StateSuffix = " pmag20",
            SeatPos = new Vector3(-0.00403f, 0.09136f, -0.02532f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.0294f, -0.00414f, 0.14685f, 0.98871f),
            ShiftTravel = 0.00951f,
        };

        public static readonly MagAnimFamily Pmag40 = new MagAnimFamily
        {
            Key = "pmag40",
            StateSuffix = " pmag40",
            SeatPos = new Vector3(-0.00403f, 0.0908f, -0.02535f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.02935f, -0.00442f, 0.15692f, 0.98717f),
            ShiftTravel = 0.00951f,
        };

        public static readonly MagAnimFamily Stanag60 = new MagAnimFamily
        {
            Key = "stanag60",
            StateSuffix = " stanag60",
            SeatPos = new Vector3(-0.00465f, 0.09269f, -0.02524f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.0294f, -0.00416f, 0.14773f, 0.98858f),
            ShiftTravel = 0.00966f,
        };

        public static readonly MagAnimFamily Stanag100 = new MagAnimFamily
        {
            Key = "stanag100",
            StateSuffix = " stanag100",
            SeatPos = new Vector3(-0.00465f, 0.09269f, -0.02524f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.02939f, -0.00421f, 0.14944f, 0.98833f),
            ShiftTravel = 0.00966f,
        };

        public static readonly MagAnimFamily D60 = new MagAnimFamily
        {
            Key = "d60",
            StateSuffix = " d60",
            SeatPos = new Vector3(-0.00403f, 0.09227f, -0.02527f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.02939f, -0.00419f, 0.14859f, 0.98845f),
            ShiftTravel = 0.00949f,
        };

        public static readonly MagAnimFamily Aug30 = new MagAnimFamily
        {
            Key = "aug30",
            StateSuffix = " aug30",
            SeatPos = new Vector3(-0.00403f, 0.1012f, 0.00494f),
            SeatRot = new Quaternion(0.00681f, 0f, -0.0005f, 0.99998f),
            AnimSeatRot = new Quaternion(0.0074f, -0.00087f, 0.14782f, 0.98899f),
            ShiftTravel = 0.01025f,
        };

        public static readonly MagAnimFamily Sg550 = new MagAnimFamily
        {
            Key = "sg550",
            StateSuffix = " sg550",
            SeatPos = new Vector3(0.00432f, 0.09124f, -0.02444f),
            SeatRot = new Quaternion(0.01425f, 0f, 0f, 0.9999f),
            AnimSeatRot = new Quaternion(0.01477f, -0.00201f, 0.15064f, 0.98848f),
            ShiftTravel = 0.0096f,
        };

        public static readonly MagAnimFamily Ak101 = new MagAnimFamily
        {
            Key = "ak101",
            StateSuffix = " ak101",
            SeatPos = new Vector3(0.00343f, 0.1036f, -0.02396f),
            SeatRot = new Quaternion(0.01345f, 0f, 0f, 0.99991f),
            AnimSeatRot = new Quaternion(0.01399f, -0.00182f, 0.14539f, 0.98927f),
            ShiftTravel = 0.00942f,
        };

        public static readonly MagAnimFamily Cwp = new MagAnimFamily
        {
            Key = "cwp",
            StateSuffix = " cwp",
            SeatPos = new Vector3(0.00343f, 0.10568f, -0.02662f),
            SeatRot = new Quaternion(0.00058f, 0f, 0f, 1f),
            AnimSeatRot = new Quaternion(0.00129f, 0f, 0.14639f, 0.98923f),
            ShiftTravel = 0.00934f,
        };

        public static readonly MagAnimFamily Saiga10 = new MagAnimFamily
        {
            Key = "saiga10",
            StateSuffix = " saiga10",
            SeatPos = new Vector3(0.00343f, 0.1042f, -0.02516f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.02961f, -0.00243f, 0.08664f, 0.9958f),
            ShiftTravel = 0.00941f,
        };

        public static readonly MagAnimFamily Ak12 = new MagAnimFamily
        {
            Key = "ak12",
            StateSuffix = " ak12",
            SeatPos = new Vector3(-0.00448f, 0.10524f, -0.02144f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.02948f, -0.00355f, 0.12608f, 0.99158f),
            ShiftTravel = 0.00951f,
        };

        public static readonly MagAnimFamily Ak45 = new MagAnimFamily
        {
            Key = "ak45",
            StateSuffix = " ak45",
            SeatPos = new Vector3(0.00343f, 0.1042f, -0.02516f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.02962f, -0.0023f, 0.08188f, 0.9962f),
            ShiftTravel = 0.00941f,
        };

        public static readonly MagAnimFamily Ak60 = new MagAnimFamily
        {
            Key = "ak60",
            StateSuffix = " ak60",
            SeatPos = new Vector3(0.00343f, 0.10426f, -0.02622f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.02961f, -0.00245f, 0.08724f, 0.99574f),
            ShiftTravel = 0.00941f,
        };

        public static readonly MagAnimFamily Rpk95 = new MagAnimFamily
        {
            Key = "rpk95",
            StateSuffix = " rpk95",
            SeatPos = new Vector3(-0.00443f, 0.09839f, -0.02199f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.02961f, -0.00245f, 0.08725f, 0.99574f),
            ShiftTravel = 0.00975f,
        };

        public static readonly MagAnimFamily Cmag100 = new MagAnimFamily
        {
            Key = "cmag100",
            StateSuffix = " cmag100",
            SeatPos = new Vector3(0.00394f, 0.09252f, -0.02452f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.02962f, -0.00235f, 0.0839f, 0.99603f),
            ShiftTravel = 0.00953f,
        };

        public static readonly MagAnimFamily Glock17 = new MagAnimFamily
        {
            Key = "glock17",
            StateSuffix = " glock17",
            SeatPos = new Vector3(-0.00144f, 0.12467f, 0.02081f),
            SeatRot = new Quaternion(0.01468f, 0f, 0f, 0.99989f),
            AnimSeatRot = new Quaternion(0.00113f, 0.01396f, -0.9973f, 0.07212f),
            ShiftTravel = 0.01022f,
        };

        public static readonly MagAnimFamily Glock33 = new MagAnimFamily
        {
            Key = "glock33",
            StateSuffix = " glock33",
            SeatPos = new Vector3(-0.00014f, 0.12467f, 0.02081f),
            SeatRot = new Quaternion(0.01468f, 0f, 0f, 0.99989f),
            AnimSeatRot = new Quaternion(0.00106f, 0.01396f, -0.99761f, 0.06762f),
            ShiftTravel = 0.00929f,
        };

        public static readonly MagAnimFamily Glock50 = new MagAnimFamily
        {
            Key = "glock50",
            StateSuffix = " glock50",
            SeatPos = new Vector3(0.00041f, 0.12428f, 0.02247f),
            SeatRot = new Quaternion(0.01468f, 0f, 0f, 0.99989f),
            AnimSeatRot = new Quaternion(0.0012f, 0.01396f, -0.99691f, 0.07727f),
            ShiftTravel = 0.01003f,
        };

        public static readonly MagAnimFamily M9a3 = new MagAnimFamily
        {
            Key = "m9a3",
            StateSuffix = " m9a3",
            SeatPos = new Vector3(0.00034f, 0.13953f, 0.02798f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.02535f, 0.01485f, -0.52282f, 0.85194f),
            ShiftTravel = 0.00961f,
        };

        public static readonly MagAnimFamily M1911 = new MagAnimFamily
        {
            Key = "m1911",
            StateSuffix = " m1911",
            SeatPos = new Vector3(-0.00016f, 0.09984f, 0.00445f),
            SeatRot = new Quaternion(-0.01579f, 0f, 0f, 0.99988f),
            AnimSeatRot = new Quaternion(-0.01498f, 0.00209f, 0.12552f, 0.99198f),
            ShiftTravel = 0.01227f,
        };

        public static readonly MagAnimFamily Fn57 = new MagAnimFamily
        {
            Key = "fn57",
            StateSuffix = " fn57",
            SeatPos = new Vector3(-0.00401f, 0.14328f, 0.03281f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.01921f, -0.0216f, 0.76206f, 0.64686f),
            ShiftTravel = 0.00787f,
        };

        public static readonly MagAnimFamily Deagle = new MagAnimFamily
        {
            Key = "deagle",
            StateSuffix = " deagle",
            SeatPos = new Vector3(-0.00016f, 0.1486f, 0.02857f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.0035f, 0.02816f, -0.99276f, 0.11672f),
            ShiftTravel = 0.01399f,
        };

        public static readonly MagAnimFamily Sg_sb5 = new MagAnimFamily
        {
            Key = "sg_sb5",
            StateSuffix = " sg_sb5",
            SeatPos = new Vector3(-0.00016f, 0.0986f, -0.04234f),
            SeatRot = new Quaternion(-0.01314f, 0f, 0f, 0.99991f),
            AnimSeatRot = new Quaternion(-0.01245f, -0.0002f, -0.01596f, 0.9998f),
            ShiftTravel = 0.02018f,
        };

        public static readonly MagAnimFamily Sg_sai10 = new MagAnimFamily
        {
            Key = "sg_sai10",
            StateSuffix = " sg_sai10",
            SeatPos = new Vector3(-0.00016f, 0.0986f, -0.04262f),
            SeatRot = new Quaternion(-0.01314f, 0f, 0f, 0.99991f),
            AnimSeatRot = new Quaternion(-0.01245f, -0.0002f, -0.01586f, 0.9998f),
            ShiftTravel = 0.02015f,
        };

        public static readonly MagAnimFamily Sg_power20 = new MagAnimFamily
        {
            Key = "sg_power20",
            StateSuffix = " sg_power20",
            SeatPos = new Vector3(0.00003f, 0.09609f, -0.04247f),
            SeatRot = new Quaternion(-0.07129f, 0f, 0f, 0.99746f),
            AnimSeatRot = new Quaternion(-0.05389f, -0.04647f, -0.64418f, 0.76155f),
            ShiftTravel = 0.02092f,
        };

        public static readonly MagAnimFamily Sg_mdarms20 = new MagAnimFamily
        {
            Key = "sg_mdarms20",
            StateSuffix = " sg_mdarms20",
            SeatPos = new Vector3(-0.0014f, 0.09753f, -0.04348f),
            SeatRot = new Quaternion(-0.09054f, 0f, 0f, 0.99589f),
            AnimSeatRot = new Quaternion(-0.06048f, -0.06743f, -0.73632f, 0.67054f),
            ShiftTravel = 0.0183f,
        };

        public static readonly MagAnimFamily Sg_aa12box = new MagAnimFamily
        {
            Key = "sg_aa12box",
            StateSuffix = " sg_aa12box",
            SeatPos = new Vector3(-0.00016f, 0.09355f, -0.03664f),
            SeatRot = new Quaternion(0.02756f, 0f, 0f, 0.99962f),
            AnimSeatRot = new Quaternion(0.02158f, 0.01738f, -0.64581f, 0.763f),
            ShiftTravel = 0.02129f,
        };

        public static readonly MagAnimFamily Sg_aa12drum = new MagAnimFamily
        {
            Key = "sg_aa12drum",
            StateSuffix = " sg_aa12drum",
            SeatPos = new Vector3(-0.00016f, 0.15854f, 0.03888f),
            SeatRot = new Quaternion(0.72632f, 0f, 0f, 0.68735f),
            AnimSeatRot = new Quaternion(0.54525f, 0.47996f, -0.45481f, 0.51526f),
            ShiftTravel = 0.02088f,
        };

        public static readonly MagAnimFamily Ar10_kac10 = new MagAnimFamily
        {
            Key = "ar10_kac10",
            StateSuffix = " ar10_kac10",
            SeatPos = new Vector3(0.00547f, 0.11311f, 0.0201f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.02256f, 0.0185f, -0.65171f, 0.75791f),
            ShiftTravel = 0.01224f,
        };

        public static readonly MagAnimFamily Ar10_kac20 = new MagAnimFamily
        {
            Key = "ar10_kac20",
            StateSuffix = " ar10_kac20",
            SeatPos = new Vector3(0.00547f, 0.11311f, 0.0201f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.02255f, 0.01851f, -0.6521f, 0.75757f),
            ShiftTravel = 0.01224f,
        };

        public static readonly MagAnimFamily Ar10_pmag20 = new MagAnimFamily
        {
            Key = "ar10_pmag20",
            StateSuffix = " ar10_pmag20",
            SeatPos = new Vector3(-0.00536f, 0.11261f, 0.02028f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.02259f, 0.01846f, -0.65022f, 0.75919f),
            ShiftTravel = 0.01242f,
        };

        public static readonly MagAnimFamily Ar10_l7 = new MagAnimFamily
        {
            Key = "ar10_l7",
            StateSuffix = " ar10_l7",
            SeatPos = new Vector3(-0.00521f, 0.11384f, 0.02067f),
            SeatRot = new Quaternion(0.02607f, 0f, 0f, 0.99966f),
            AnimSeatRot = new Quaternion(0.02035f, 0.01653f, -0.65024f, 0.75928f),
            ShiftTravel = 0.01223f,
        };

        public static readonly MagAnimFamily M14_20 = new MagAnimFamily
        {
            Key = "m14_20",
            StateSuffix = " m14_20",
            SeatPos = new Vector3(-0.0047f, 0.15569f, 0.00219f),
            SeatRot = new Quaternion(0.03779f, 0f, 0f, 0.99929f),
            AnimSeatRot = new Quaternion(0.02973f, 0.0236f, -0.63504f, 0.77154f),
            ShiftTravel = 0.01296f,
        };

        public static readonly MagAnimFamily M14_x50 = new MagAnimFamily
        {
            Key = "m14_x50",
            StateSuffix = " m14_x50",
            SeatPos = new Vector3(0.00331f, 0.1551f, 0.00356f),
            SeatRot = new Quaternion(0.02255f, 0f, 0f, 0.99975f),
            AnimSeatRot = new Quaternion(0.01764f, 0.01428f, -0.65205f, 0.75784f),
            ShiftTravel = 0.01265f,
        };

        public static readonly MagAnimFamily Fal20 = new MagAnimFamily
        {
            Key = "fal20",
            StateSuffix = " fal20",
            SeatPos = new Vector3(-0.00543f, 0.16001f, 0.00407f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.02255f, 0.0185f, -0.65178f, 0.75785f),
            ShiftTravel = 0.0125f,
        };

        public static readonly MagAnimFamily Fal30 = new MagAnimFamily
        {
            Key = "fal30",
            StateSuffix = " fal30",
            SeatPos = new Vector3(-0.00543f, 0.16001f, 0.00407f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.0226f, 0.01845f, -0.64992f, 0.75944f),
            ShiftTravel = 0.0125f,
        };

        public static readonly MagAnimFamily Fal_x50 = new MagAnimFamily
        {
            Key = "fal_x50",
            StateSuffix = " fal_x50",
            SeatPos = new Vector3(0.00375f, 0.16009f, 0.00278f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.02228f, 0.0188f, -0.66219f, 0.74877f),
            ShiftTravel = 0.01258f,
        };

        public static readonly MagAnimFamily Aics10 = new MagAnimFamily
        {
            Key = "aics10",
            StateSuffix = " aics10",
            SeatPos = new Vector3(-0.00016f, 0.13099f, 0.00021f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.02166f, 0.01945f, -0.68508f, 0.72788f),
            ShiftTravel = 0.01257f,
        };

        public static readonly MagAnimFamily Aics5 = new MagAnimFamily
        {
            Key = "aics5",
            StateSuffix = " aics5",
            SeatPos = new Vector3(-0.00016f, 0.13282f, 0.00091f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.02203f, 0.01907f, -0.67181f, 0.74015f),
            ShiftTravel = 0.01257f,
        };

        public static readonly MagAnimFamily Ar10_x25 = new MagAnimFamily
        {
            Key = "ar10_x25",
            StateSuffix = " ar10_x25",
            SeatPos = new Vector3(0.00304f, 0.1097f, 0.02084f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.02255f, 0.0185f, -0.65181f, 0.75782f),
            ShiftTravel = 0.01144f,
        };

        public static readonly MagAnimFamily Ak762_30 = new MagAnimFamily
        {
            Key = "ak762_30",
            StateSuffix = " ak762_30",
            SeatPos = new Vector3(0.00541f, 0.1033f, -0.02381f),
            SeatRot = new Quaternion(0.01609f, 0f, 0f, 0.99987f),
            AnimSeatRot = new Quaternion(0.01275f, 0.01005f, -0.65138f, 0.75857f),
            ShiftTravel = 0.01132f,
        };

        public static readonly MagAnimFamily Ak762_poly30 = new MagAnimFamily
        {
            Key = "ak762_poly30",
            StateSuffix = " ak762_poly30",
            SeatPos = new Vector3(0.00541f, 0.1033f, -0.02381f),
            SeatRot = new Quaternion(0.01609f, 0f, 0f, 0.99987f),
            AnimSeatRot = new Quaternion(0.0129f, 0.00989f, -0.64071f, 0.76761f),
            ShiftTravel = 0.01132f,
        };

        public static readonly MagAnimFamily Ak762_40 = new MagAnimFamily
        {
            Key = "ak762_40",
            StateSuffix = " ak762_40",
            SeatPos = new Vector3(0.00541f, 0.1033f, -0.02381f),
            SeatRot = new Quaternion(0.01609f, 0f, 0f, 0.99987f),
            AnimSeatRot = new Quaternion(0.01276f, 0.01004f, -0.65109f, 0.75882f),
            ShiftTravel = 0.01132f,
        };

        public static readonly MagAnimFamily Ak762_15 = new MagAnimFamily
        {
            Key = "ak762_15",
            StateSuffix = " ak762_15",
            SeatPos = new Vector3(0.00541f, 0.1033f, -0.02381f),
            SeatRot = new Quaternion(0.01609f, 0f, 0f, 0.99987f),
            AnimSeatRot = new Quaternion(0.01264f, 0.01017f, -0.6592f, 0.7518f),
            ShiftTravel = 0.01132f,
        };

        public static readonly MagAnimFamily Ak762_x47 = new MagAnimFamily
        {
            Key = "ak762_x47",
            StateSuffix = " ak762_x47",
            SeatPos = new Vector3(0.00339f, 0.0998f, -0.02559f),
            SeatRot = new Quaternion(-0.0009f, 0f, 0f, 1f),
            AnimSeatRot = new Quaternion(-0.00022f, -0.00105f, -0.67806f, 0.73501f),
            ShiftTravel = 0.01098f,
        };

        public static readonly MagAnimFamily Ak762_aka16 = new MagAnimFamily
        {
            Key = "ak762_aka16",
            StateSuffix = " ak762_aka16",
            SeatPos = new Vector3(0.00541f, 0.1033f, -0.02381f),
            SeatRot = new Quaternion(0.01609f, 0f, 0f, 0.99987f),
            AnimSeatRot = new Quaternion(0.01276f, 0.01004f, -0.65063f, 0.75922f),
            ShiftTravel = 0.01132f,
        };

        public static readonly MagAnimFamily Ak762_molot75 = new MagAnimFamily
        {
            Key = "ak762_molot75",
            StateSuffix = " ak762_molot75",
            SeatPos = new Vector3(-0.00452f, 0.1048f, -0.02417f),
            SeatRot = new Quaternion(0.00437f, 0f, 0f, 0.99999f),
            AnimSeatRot = new Quaternion(0.00332f, -0.00275f, 0.75161f, 0.65959f),
            ShiftTravel = 0.01135f,
        };

        public static readonly MagAnimFamily Sks20 = new MagAnimFamily
        {
            Key = "sks20",
            StateSuffix = " sks20",
            SeatPos = new Vector3(0.005f, 0.10549f, -0.0805f),
            SeatRot = new Quaternion(-0.03627f, 0f, 0f, 0.99934f),
            AnimSeatRot = new Quaternion(-0.02699f, -0.02405f, -0.65086f, 0.75833f),
            ShiftTravel = 0.01139f,
        };

        public static readonly MagAnimFamily Sks35 = new MagAnimFamily
        {
            Key = "sks35",
            StateSuffix = " sks35",
            SeatPos = new Vector3(0.005f, 0.10506f, -0.0821f),
            SeatRot = new Quaternion(-0.03627f, 0f, 0f, 0.99934f),
            AnimSeatRot = new Quaternion(-0.027f, -0.02404f, -0.65057f, 0.75858f),
            ShiftTravel = 0.01139f,
        };

        public static readonly MagAnimFamily Sks_kci75 = new MagAnimFamily
        {
            Key = "sks_kci75",
            StateSuffix = " sks_kci75",
            SeatPos = new Vector3(-0.00016f, 0.10781f, -0.08047f),
            SeatRot = new Quaternion(-0.05577f, 0f, 0f, 0.99844f),
            AnimSeatRot = new Quaternion(-0.04307f, -0.03515f, -0.62197f, 0.78107f),
            ShiftTravel = 0.01082f,
        };

        public static readonly MagAnimFamily Mp5_20 = new MagAnimFamily
        {
            Key = "mp5_20",
            StateSuffix = " mp5_20",
            SeatPos = new Vector3(-0.00236f, 0.09444f, 0.01971f),
            SeatRot = new Quaternion(-0.04986f, 0f, 0f, 0.99876f),
            AnimSeatRot = new Quaternion(-0.00356f, -0.05042f, -0.99606f, 0.07287f),
            ShiftTravel = 0.0095f,
        };

        public static readonly MagAnimFamily Mp5_30 = new MagAnimFamily
        {
            Key = "mp5_30",
            StateSuffix = " mp5_30",
            SeatPos = new Vector3(-0.00016f, 0.09683f, 0.01936f),
            SeatRot = new Quaternion(-0.04986f, 0f, 0f, 0.99876f),
            AnimSeatRot = new Quaternion(-0.00367f, -0.05041f, -0.99589f, 0.07511f),
            ShiftTravel = 0.00956f,
        };

        public static readonly MagAnimFamily Mp5_x5 = new MagAnimFamily
        {
            Key = "mp5_x5",
            StateSuffix = " mp5_x5",
            SeatPos = new Vector3(0.00196f, 0.09683f, 0.01936f),
            SeatRot = new Quaternion(-0.04986f, 0f, 0f, 0.99876f),
            AnimSeatRot = new Quaternion(-0.0036f, -0.05041f, -0.996f, 0.0737f),
            ShiftTravel = 0.00985f,
        };

        public static readonly MagAnimFamily Mpx30 = new MagAnimFamily
        {
            Key = "mpx30",
            StateSuffix = " mpx30",
            SeatPos = new Vector3(0.00386f, 0.08984f, 0.00651f),
            SeatRot = new Quaternion(-0.01245f, 0f, 0f, 0.99992f),
            AnimSeatRot = new Quaternion(-0.00076f, -0.0131f, -0.99765f, 0.06718f),
            ShiftTravel = 0.00954f,
        };

        public static readonly MagAnimFamily Mpx41 = new MagAnimFamily
        {
            Key = "mpx41",
            StateSuffix = " mpx41",
            SeatPos = new Vector3(0.00386f, 0.08984f, 0.00651f),
            SeatRot = new Quaternion(-0.01245f, 0f, 0f, 0.99992f),
            AnimSeatRot = new Quaternion(-0.00079f, -0.0131f, -0.99744f, 0.07024f),
            ShiftTravel = 0.00954f,
        };

        public static readonly MagAnimFamily Mpx_f5 = new MagAnimFamily
        {
            Key = "mpx_f5",
            StateSuffix = " mpx_f5",
            SeatPos = new Vector3(0.00178f, 0.09329f, 0.00821f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.00389f, 0.02811f, -0.9911f, 0.13008f),
            ShiftTravel = 0.0079f,
        };

        public static readonly MagAnimFamily Uzi20 = new MagAnimFamily
        {
            Key = "uzi20",
            StateSuffix = " uzi20",
            SeatPos = new Vector3(0.00443f, 0.16975f, 0.02496f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.00409f, 0.02809f, -0.9902f, 0.13675f),
            ShiftTravel = 0.00938f,
        };

        public static readonly MagAnimFamily Uzi32 = new MagAnimFamily
        {
            Key = "uzi32",
            StateSuffix = " uzi32",
            SeatPos = new Vector3(0.00443f, 0.16975f, 0.02496f),
            SeatRot = new Quaternion(0.02904f, 0f, 0f, 0.99958f),
            AnimSeatRot = new Quaternion(0.00186f, 0.0283f, -0.9977f, 0.06164f),
            ShiftTravel = 0.00938f,
        };

        public static readonly MagAnimFamily Ump25 = new MagAnimFamily
        {
            Key = "ump25",
            StateSuffix = " ump25",
            SeatPos = new Vector3(0.00118f, 0.08472f, 0.00118f),
            SeatRot = new Quaternion(-0.08054f, 0f, 0f, 0.99675f),
            AnimSeatRot = new Quaternion(-0.07959f, 0.00664f, 0.08123f, 0.99349f),
            ShiftTravel = 0.0136f,
        };

        public static readonly MagAnimFamily P90_50 = new MagAnimFamily
        {
            Key = "p90_50",
            StateSuffix = " p90_50",
            SeatPos = new Vector3(-0.00062f, 0.08358f, -0.0966f),
            SeatRot = new Quaternion(0.08334f, 0f, 0f, 0.99652f),
            AnimSeatRot = new Quaternion(0.05408f, -0.06324f, 0.76261f, 0.64149f),
            ShiftTravel = 0.03002f,
        };

        public static readonly MagAnimFamily Ppsh35 = new MagAnimFamily
        {
            Key = "ppsh35",
            StateSuffix = " ppsh35",
            SeatPos = new Vector3(-0.00016f, 0.09624f, 0.00143f),
            SeatRot = new Quaternion(-0.01459f, 0f, 0f, 0.99989f),
            AnimSeatRot = new Quaternion(-0.00842f, 0.01219f, 0.7967f, 0.60419f),
            ShiftTravel = 0.00987f,
        };

        public static readonly MagAnimFamily Mp7_30 = new MagAnimFamily
        {
            Key = "mp7_30",
            StateSuffix = " mp7_30",
            SeatPos = new Vector3(-0.00376f, 0.14031f, 0.01419f),
            SeatRot = new Quaternion(0.0209f, 0f, 0f, 0.99978f),
            AnimSeatRot = new Quaternion(0.01649f, 0.01308f, -0.64632f, 0.76278f),
            ShiftTravel = 0.00812f,
        };

        public static readonly MagAnimFamily Ppsh71 = new MagAnimFamily
        {
            Key = "ppsh71",
            StateSuffix = " ppsh71",
            SeatPos = new Vector3(-0.00016f, 0.09517f, 0.00034f),
            SeatRot = new Quaternion(-0.00053f, 0f, 0f, 1f),
            AnimSeatRot = new Quaternion(0.00018f, 0.00013f, 0.10661f, 0.9943f),
            ShiftTravel = 0.00949f,
        };

        // Base controller clips. Extended clips and unlisted magazines are resolved separately.
        public static readonly Dictionary<string, MagAnimFamily> ByTemplate = new Dictionary<string, MagAnimFamily>
        {
            ["55d480c04bdc2d1d4e8b456a"] = Ak545, // 6l23
            ["5cbdaf89ae9215000e5b9c94"] = Ak545, // 6l23 plum
            ["564ca99c4bdc2d16268b4589"] = Ak545, // 6l20
            ["5aaa4194e5b5b055d06310a5"] = Ak545, // pmag 30 ak74
            ["5aaa5e60e5b5b000140293d6"] = Stanag10, // pmag 10
            ["5448c1d04bdc2dff2f8b4569"] = Pmag20, // pmag 20
            ["544a378f4bdc2d30388b4567"] = Pmag40, // pmag 40
            ["5d1340bdd7ad1a0e8d245aab"] = Pmag40, // pmag 40 fde
            ["544a37c44bdc2d25388b4567"] = Stanag60, // surefire mag5-60
            ["5c6592372e221600133e47d7"] = Stanag100, // surefire mag5-100
            ["59c1383d86f774290a37e0ca"] = D60, // pmag d-60
            ["62e7c98b550c8218d602cbb4"] = Aug30, // aug 30
            ["630e1adbbd357927e4007c09"] = Aug30, // aug 10
            ["630e295c984633f1fb0e7c30"] = Aug30, // aug 42
            ["62307b7b10d2321fa8741921"] = Sg550, // g36 30
            ["5ac66c5d5acfc4001718d314"] = Ak101, // 6l29 ak-101
            ["6764139c44b3c96e7b0e2f7b"] = Ak101, // molot .223 45
            ["5c0548ae0db834001966a3c2"] = Cwp, // arsenal cwp 30
            ["55d4837c4bdc2d1d4e8b456c"] = Saiga10, // saiga 545 10
            ["64b9e265c94d0d15c5027e35"] = Saiga10, // saiga mk 545 20
            ["5bed61680db834001d2c45ab"] = Ak12, // ak-12 30
            ["649ec30cb013f04a700e60fb"] = Ak12, // ak-12 early 30
            ["564ca9df4bdc2d35148b4569"] = Ak45, // 6l18 45
            ["55d481904bdc2d8c2f8b456a"] = Ak45, // 6l26 45
            ["55d482194bdc2d1d4e8b456b"] = Ak60, // 6l31 60
            ["5bed625c0db834001c062946"] = Rpk95, // rpk-16 95 drum
            ["6761765f1f08ed5e8800b7a6"] = Cmag100, // beta c-mag 100
            ["5a718b548dc32e000d46d262"] = Glock17, // Glock 9x19 17
            ["63076701a987397c0816d21b"] = Glock17, // G19X 19
            ["671d8ac8a3e45c1f59082799"] = Glock17, // G19X 999
            ["5a718da68dc32e000d46d264"] = Glock17, // GL9 21
            ["5fb651b52b1b027b1f50bcff"] = Glock17, // Glock .45 13
            ["5a7ad2e851dfba0016153692"] = Glock33, // Big Stick 33
            ["630767c37d50ff5e8a1ea71a"] = Glock33, // Big Stick 31
            ["630769c4962d0247b029dc60"] = Glock33, // Big Stick 24
            ["676176b762e0497044079f49"] = Glock33, // CX4 30
            ["5fb651dc85f90547f674b6f4"] = Glock33, // G30 MagEx 30
            ["5a718f958dc32e00094b97e7"] = Glock50, // G SGMT 50
            ["55d485be4bdc2d962f8b456f"] = Glock50, // PM drum 84
            ["5cadc2e0ae9215051e1c21e7"] = M9a3, // M9A3 17
            ["56d59948d2720bb7418b4582"] = M9a3, // P226 15
            ["5c920e902e221644f31c3c99"] = M9a3, // P226 20
            ["576a5ed62459771e9c2096cb"] = M9a3, // MP-443 18
            ["671d8617a3e45c1f5908278c"] = M9a3, // MP-443 999
            ["602286df23506e50807090c6"] = M9a3, // PL-15 16
            ["59f99a7d86f7745b134aa97b"] = M9a3, // SR-1MP 18
            ["5a17fb03fcdbcbcae668728f"] = M9a3, // APS 20
            ["6193d338de3cdf1d2614a6fc"] = M9a3, // USP45 12
            ["6193d3149fb0c665d5490e32"] = M9a3, // USP45T 12
            ["671d8b8c0959c721a50ca838"] = M9a3, // USP45T 999
            ["5ef3448ab37dfd6af863525c"] = M1911, // Mec-Gar 11
            ["5e81c4ca763d9f754677befa"] = M1911, // 1911 7
            ["5f3e77b26cda304dcc634057"] = M1911, // Wilson 7
            ["671d8b38b769f0d88c0950f8"] = M1911, // Wilson 999
            ["571a29dc2459771fb2755a6a"] = M1911, // tt-105 8
            ["671d85439ae8365d69117ba6"] = M1911, // tt-105 999
            ["5448c12b4bdc2d02308b456f"] = M1911, // PM 8
            ["670e8eab8c1bb0e5a7075acf"] = M1911, // PM 999
            ["5d3eb5eca4b9363b1f22f8e4"] = Fn57, // 5-7 20
            ["668fe5c5f35310705d02b696"] = Deagle, // DE 7
            ["669fa435803b94fb5d0e3a76"] = Deagle, // DE 9
            ["57616a9e2459773c7a400234"] = Sg_sb5, // saiga-12 sb.5 5
            ["5a966f51a2750c00156aacf6"] = Sg_sai10, // saiga-12 sai-02 10
            ["5cf8f3b0d7f00c00217872ef"] = Sg_power20, // saiga-12 maxrounds powermag 20
            ["674fe8f6f34d761ab8020cc8"] = Sg_mdarms20, // saiga-12 md arms 20 drum
            ["66ffaab91f7492c901027bb8"] = Sg_aa12box, // aa-12 8 box
            ["6709133fa532466d5403fb7c"] = Sg_aa12drum, // aa-12 20 drum
            ["5df8f535bb49d91fb446d6b0"] = Ar10_kac10, // ar-10 kac 10
            ["617130016c780c1e710c9a24"] = Ar10_kac10, // hk417/g28 10
            ["5df8f541c41b2312ea3335e3"] = Ar10_kac20, // ar-10 kac 20
            ["618168dc8004cc50514c34fc"] = Ar10_kac20, // scar-h 20
            ["6183d53f1cb55961fa0fdcda"] = Ar10_kac20, // scar-h 20 fde
            ["5a3501acc4a282000d72293a"] = Ar10_pmag20, // ar-10 pmag sr-lr 20
            ["617131a4568c120fdd29482d"] = Ar10_pmag20, // hk417/g28 20
            ["65293c38fc460e50a509cb25"] = Ar10_l7, // ar-10 lancer l7awm 20
            ["65293c7a17e14363030ad308"] = Ar10_l7, // ar-10 lancer l7awm 25
            ["5aaf8a0be5b5b00015693243"] = M14_20, // m1a 20
            ["5addcce35acfc4001a5fc635"] = M14_20, // m14 30
            ["64b9e2037fdfb81df81e3c25"] = M14_20, // m1a 10
            ["5addccf45acfc400185c2989"] = M14_x50, // m14 x-14 50 drum
            ["5b099ac65acfc400186331e1"] = Fal20, // sa58/fal 20
            ["5b7c2d1d5acfc43d1028532a"] = Fal20, // sa58/fal mmw 20
            ["5b7bef1e5acfc43d82528402"] = Fal20, // sa58/fal 10
            ["5b7bef5d5acfc43bca7067a3"] = Fal30, // sa58/fal 30
            ["5b7d37845acfc400170e2f87"] = Fal30, // sa58/fal/slr 30
            ["5b7bef9c5acfc43d102852ec"] = Fal_x50, // sa58/fal x-fal 50 drum
            ["5d25a6538abbc306c62e630d"] = Aics10, // m700 aics 10
            ["5d25a7b88abbc3054f3e60bc"] = Aics10, // m700 pmag ac 10
            ["5d25a6a48abbc306c62e6310"] = Aics10, // m700 mdt aics 12
            ["5d25af8f8abbc3055079fec5"] = Aics10, // m700 promag aa-70 10
            ["5cf12a15d7f00c05464b293f"] = Aics10, // m700 promag aa-70 20
            ["5bfeaa0f0db834001b734927"] = Aics10, // m700 wyatt 10
            ["5888988e24597752fe43a6fa"] = Aics10, // dvl-10 10
            ["628120f210e26c1f344e6558"] = Aics10, // axmc 7.62x51 10
            ["5c503ad32e2216398b5aada2"] = Aics10, // vpo-101 10
            ["5ce69cbad7f00c00b61c5098"] = Aics5, // m700 pmag ac 5
            ["5d25a4a98abbc30b917421a4"] = Aics5, // m700 aics 5
            ["5bfea7ad0db834001c38f1ee"] = Aics5, // m700 wyatt 5
            ["5df25b6c0b92095fd441e4cf"] = Aics5, // t-5000m 5
            ["5c503ac82e221602b21d6e9a"] = Aics5, // vpo-101 5
            ["6761770e48fa5c377e06fc3c"] = Ar10_x25, // ar-10 x-25 50 drum
            ["59d625f086f774661516605d"] = Ak762_30, // ak 30 '55
            ["5a01c29586f77474660c694c"] = Ak762_30, // ak 6l10 bakelite 30
            ["5ac66bea5acfc43b321d4aec"] = Ak762_30, // ak-103 30
            ["5a0060fc86f7745793204432"] = Ak762_30, // akms aluminium 30
            ["5b1fd4e35acfc40018633c39"] = Ak762_30, // ak aluminium 10
            ["59d6272486f77466146386ff"] = Ak762_poly30, // ak pmag 30
            ["5e21a3c67e40bd02257a008a"] = Ak762_poly30, // ak pmag 30 banana
            ["59fafc5086f7740dbe19f6c3"] = Ak762_poly30, // ak us palm ak30 black
            ["59fafc9386f774067d462453"] = Ak762_poly30, // ak us palm ak30 fde
            ["6272874a6c47bd74f92e2087"] = Ak762_poly30, // ak fab ultimag 30r
            ["64b9cf0ac12b9c38db26923a"] = Ak762_poly30, // ak pmag 20
            ["59e5f5a486f7746c530b3ce2"] = Ak762_40, // ak molot 6p2.sb-11 40
            ["5b1fb3e15acfc4001637f068"] = Ak762_40, // ak 6p2 bakelite 40
            ["59e5d83b86f7745aed03d262"] = Ak762_15, // ak ribbed metal 10
            ["5de653abf76fdc1ce94a5a2a"] = Ak762_15, // vpo-215 .366 4
            ["5cfe8010d7ad1a59283b14c6"] = Ak762_x47, // ak x-47 50 drum
            ["5c6175362e221600133e3b94"] = Ak762_aka16, // ak promag ak-a-16 73 drum
            ["5cbdc23eae9215001136a407"] = Ak762_molot75, // ak molot 75 drum
            ["587df583245977373c4f1129"] = Sks20, // sks tapco 6610 20
            ["5c5970672e221602b21d7855"] = Sks35, // sks promag aalvx 35
            ["61695095d92c473c7702147a"] = Sks_kci75, // sks kci 75 drum
            ["5d2f213448f0355009199284"] = Mp5_20, // mp5 20
            ["5926c3b286f774640d189b6b"] = Mp5_30, // mp5 30
            ["57d14e1724597714010c3f4b"] = Mp5_30, // pp-91 20
            ["57d1519e24597714373db79d"] = Mp5_30, // pp-91 30
            ["5a351711c4a282000b1521a4"] = Mp5_x5, // mp5 x-5 50 drum
            ["6749c40822a2740bb408d066"] = Mp5_x5, // pp-19 f5 50 drum
            ["5894a05586f774094708ef75"] = Mpx30, // mpx 30
            ["5c5db6552e2216001026119d"] = Mpx30, // mpx 20
            ["5998529a86f774647f44f421"] = Mpx30, // pp-19 sb7 10
            ["599860ac86f77436b225ed1a"] = Mpx30, // pp-19-01 30
            ["5c0673fb0db8340023300271"] = Mpx30, // sg-919 20
            ["5c0672ed0db834001b7353f3"] = Mpx30, // sg-919 30
            ["5c5db6652e221600113fba51"] = Mpx41, // mpx tti 41
            ["5c5db6742e2216000f1b2852"] = Mpx_f5, // mpx f5 50 drum
            ["669927203c4fda6471005cbe"] = Uzi20, // uzi 32
            ["66992713ae08c5c29e0c4f97"] = Uzi20, // uzi 20
            ["6699271b9950f5f4cd060299"] = Uzi20, // uzi 25
            ["668031ffe3e7eb26e8004cdd"] = Uzi20, // uzi pro 20
            ["66866f4ec3d473265104f381"] = Uzi20, // uzi pro 25
            ["66866f622a2296a8d9099639"] = Uzi20, // uzi pro 32
            ["5de8e8dafd6b4e6e2276dc32"] = Uzi20, // mp9 15
            ["5de8ea8ffd6b4e6e2276dc35"] = Uzi20, // mp9 20
            ["5de8eaadbbaf010b10528a6d"] = Uzi20, // mp9 25
            ["5de8eac42a78646d96665d91"] = Uzi20, // mp9 30
            ["633a98eab8b0506e48497c1a"] = Uzi20, // sr-2m 20
            ["62e153bcdb1a5c41971c1b5b"] = Uzi20, // sr-2m 30
            ["66992725ae08c5c29e0c4f9a"] = Uzi32, // uzi 40
            ["6699272a3c4fda6471005cc1"] = Uzi32, // uzi 50
            ["676176a162e0497044079f46"] = Uzi32, // uzi c-mag 100
            ["5fc3e466187fea44d52eda90"] = Ump25, // ump 25
            ["5cc70093e4a949033c734312"] = P90_50, // p90 50
            ["5ea034eb5aad6446a939737b"] = Ppsh35, // ppsh 35
            ["5ba2657ed4351e0035628ff2"] = Mp7_30, // mp7 30
            ["5ba264f6d4351e0034777d52"] = Mp7_30, // mp7 20
            ["5ba26586d4351e44f824b340"] = Mp7_30, // mp7 40
            ["5ea034f65aad6446a939737e"] = Ppsh71, // ppsh 71 drum
        };
    }
}
