//================================================================================================================================
//
//  Copyright (c) 2015-2025 VisionStar Information Technology (Shanghai) Co., Ltd. All Rights Reserved.
//  EasyAR is the registered trademark or trademark of VisionStar Information Technology (Shanghai) Co., Ltd in China
//  and other countries for the augmented reality technology developed by VisionStar Information Technology (Shanghai) Co., Ltd.
//
//================================================================================================================================

using UnityEngine;

namespace EasyAR.Mega
{
    public static class ObjectUtil
    {
        public static T FindAnyObjectByType<T>() where T : Object =>
#if UNITY_2022_3_OR_NEWER
            Object.FindAnyObjectByType<T>();
#else
            Object.FindObjectOfType<T>();
#endif

        public static T[] FindObjectsByType<T>() where T : Object =>
#if UNITY_2022_3_OR_NEWER
            Object.FindObjectsByType<T>(FindObjectsSortMode.None);
#else
            Object.FindObjectsOfType<T>();
#endif
    }
}
