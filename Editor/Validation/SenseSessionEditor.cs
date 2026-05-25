//================================================================================================================================
//
//  Copyright (c) 2020-2025 VisionStar Information Technology (Shanghai) Co., Ltd. All Rights Reserved.
//  EasyAR is the registered trademark or trademark of VisionStar Information Technology (Shanghai) Co., Ltd in China
//  and other countries for the augmented reality technology developed by VisionStar Information Technology (Shanghai) Co., Ltd.
//
//================================================================================================================================

using UnityEngine;

namespace EasyAR.Mega
{
    public static class SenseSessionEditor
    {
#if EASYAR_ENABLE_SENSE
        public static void DrawPlayModeSwitchButton() => easyar.SessionValidationTool.DrawPlayModeSwitchButton();
        public static void DrawPlayerValidationTool(MonoBehaviour session) => easyar.SessionValidationTool.DrawPlayer((easyar.ARSession)session);
        public static bool CheckSessionValidationToolUpdate(MonoBehaviour session) => easyar.SessionValidationTool.CheckForUpdate((easyar.ARSession)session);
#else
        public static void DrawPlayModeSwitchButton() { }
        public static void DrawPlayerValidationTool(MonoBehaviour session) { }
        public static bool CheckSessionValidationToolUpdate(MonoBehaviour session) => default;
#endif
    }
}
