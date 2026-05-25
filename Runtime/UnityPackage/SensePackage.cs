//================================================================================================================================
//
//  Copyright (c) 2020-2025 VisionStar Information Technology (Shanghai) Co., Ltd. All Rights Reserved.
//  EasyAR is the registered trademark or trademark of VisionStar Information Technology (Shanghai) Co., Ltd in China
//  and other countries for the augmented reality technology developed by VisionStar Information Technology (Shanghai) Co., Ltd.
//
//================================================================================================================================

#if EASYAR_HAVE_SENSE && !EASYAR_ENABLE_SENSE
#error Incompatible EasyAR Sense Unity Plugin version detected. Use the version included in the same ZIP package or one officially supported by EasyAR.
#error 检测到不支持的EasyAR Sense Unity Plugin版本，请使用同一个zip压缩包中的文件或EasyAR声明可兼容的版本!
#endif

namespace EasyAR.Mega
{
    public static class SensePackage
    {
#if EASYAR_ENABLE_SENSE
        public static bool Exist { get => true; }
        public static string Version { get => easyar.UnityPackage.Version; }
#else
        public static bool Exist { get => false; }
        public static string Version { get => null; }
#endif
    }

    public static class SenseFrameSourceChecker
    {
#if EASYAR_HAVE_ROKID
        public static bool IsRokidInScene() =>
#if UNITY_2022_3_OR_NEWER
            UnityEngine.Object.FindAnyObjectByType<easyar.RokidFrameSource>();
#else
            UnityEngine.Object.FindObjectOfType<easyar.RokidFrameSource>();
#endif
#else
        public static bool IsRokidInScene() => false;
#endif
    }
}
