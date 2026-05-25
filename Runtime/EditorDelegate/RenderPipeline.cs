//================================================================================================================================
//
//  Copyright (c) 2020-2025 VisionStar Information Technology (Shanghai) Co., Ltd. All Rights Reserved.
//  EasyAR is the registered trademark or trademark of VisionStar Information Technology (Shanghai) Co., Ltd in China
//  and other countries for the augmented reality technology developed by VisionStar Information Technology (Shanghai) Co., Ltd.
//
//================================================================================================================================

using UnityEngine;
using UnityEngine.Rendering;

namespace EasyAR.Mega
{
    public static class RenderPipeline
    {
        public static bool IsURP()
        {
#if EASYAR_ENABLE_URP
            return GraphicsSettings.currentRenderPipeline is UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
#else
            return false;
#endif
        }

        public static void RegisterBeginCameraRendering(System.Action<Camera> action, out System.Action unregister)
        {
#if EASYAR_ENABLE_URP
            if (IsURP())
            {
                void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera) => action?.Invoke(camera);
                RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
                unregister = () => { RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering; };
            }
            else
#endif
            {
                void OnPreRender(Camera camera) => action?.Invoke(camera);
                Camera.onPreCull += OnPreRender;
                unregister = () => { Camera.onPreCull -= OnPreRender; };
            }
        }

        public static void RegisterEndCameraRendering(System.Action<Camera> action, out System.Action unregister)
        {
#if EASYAR_ENABLE_URP
            if (IsURP())
            {
                void OnEndCameraRendering(ScriptableRenderContext context, Camera camera) => action?.Invoke(camera);
                RenderPipelineManager.endCameraRendering += OnEndCameraRendering;
                unregister = () => { RenderPipelineManager.endCameraRendering -= OnEndCameraRendering; };
            }
            else
#endif
            {
                void OnPostRender(Camera camera) => action?.Invoke(camera);
                Camera.onPostRender += OnPostRender;
                unregister = () => { Camera.onPostRender -= OnPostRender; };
            }
        }
    }
}
