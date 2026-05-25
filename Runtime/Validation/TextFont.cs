//================================================================================================================================
//
//  Copyright (c) 2020-2025 VisionStar Information Technology (Shanghai) Co., Ltd. All Rights Reserved.
//  EasyAR is the registered trademark or trademark of VisionStar Information Technology (Shanghai) Co., Ltd in China
//  and other countries for the augmented reality technology developed by VisionStar Information Technology (Shanghai) Co., Ltd.
//
//================================================================================================================================

using UnityEngine;

namespace EasyAR.Mega.Validation
{
    public class TextFont : MonoBehaviour
    {
        private void Awake()
        {
            var mesh = GetComponent<MeshRenderer>();
            mesh.material.shader = Shader.Find("EasyAR/Mega/Validation/Text"); ;
            var textMesh = GetComponent<TextMesh>();
            mesh.material.color = textMesh.color;
        }
    }
}
