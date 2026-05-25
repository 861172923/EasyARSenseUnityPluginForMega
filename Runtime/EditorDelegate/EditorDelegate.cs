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
    public static class EditorDelegate
    {
        public const string PackagePath = "Packages/com.easyar.mega";

#if UNITY_EDITOR
        public static class EditorGUIUtility
        {
            public static Object Load(string path) => UnityEditor.EditorGUIUtility.Load(path);
        }

        public static class EditorUtility
        {
            public static bool DisplayDialog(string title, string message, string ok, string cancel) => UnityEditor.EditorUtility.DisplayDialog(title, message, ok, cancel);
            public static bool DisplayDialog(string title, string message, string ok) => UnityEditor.EditorUtility.DisplayDialog(title, message, ok);
            public static string OpenFilePanel(string title, string directory, string extension) => UnityEditor.EditorUtility.OpenFilePanel(title, directory, extension);
            public static void SetDirty(Object target) => UnityEditor.EditorUtility.SetDirty(target);
            public static int DisplayDialogComplex(string title, string message, string ok, string cancel, string alt) => UnityEditor.EditorUtility.DisplayDialogComplex(title, message, ok, cancel, alt);
            public static void UnloadUnusedAssetsImmediate(bool includeMonoReferencesAsRoots) => UnityEditor.EditorUtility.UnloadUnusedAssetsImmediate(includeMonoReferencesAsRoots);
        }

        public static class Undo
        {
            public static void RecordObject(Object objectToUndo, string name) => UnityEditor.Undo.RecordObject(objectToUndo, name);
            public static void RegisterCreatedObjectUndo(Object objectToUndo, string name) => UnityEditor.Undo.RegisterCreatedObjectUndo(objectToUndo, name);
            public static void DestroyObjectImmediate(Object objectToUndo) => UnityEditor.Undo.DestroyObjectImmediate(objectToUndo);
        }

        public static class Selection
        {
            public static GameObject activeGameObject
            {
                get => UnityEditor.Selection.activeGameObject;
                set => UnityEditor.Selection.activeGameObject = value;
            }
        }

        public static class EditorApplication
        {
            public static void RegisterUpdate(System.Action action, out System.Action unregister)
            {
                void OnUpdate() => action?.Invoke();
                UnityEditor.EditorApplication.update += OnUpdate;
                unregister = () => { UnityEditor.EditorApplication.update -= OnUpdate; };
            }

            public static void RegisterEditModeChange(System.Action<bool> action, out System.Action unregister)
            {
                void OnPlayModeChange(UnityEditor.PlayModeStateChange status)
                {
                    if (status == UnityEditor.PlayModeStateChange.EnteredEditMode) { action?.Invoke(true); }
                    if (status == UnityEditor.PlayModeStateChange.ExitingEditMode) { action?.Invoke(false); }
                }
                UnityEditor.EditorApplication.playModeStateChanged += OnPlayModeChange;
                unregister = () => { UnityEditor.EditorApplication.playModeStateChanged -= OnPlayModeChange; };
            }
        }

        public static class SceneView
        {
            public static void RegisterDuringSceneGui(System.Action<Object> action, out System.Action unregister)
            {
                void OnSceneGUI(UnityEditor.SceneView view) => action?.Invoke(view);
                UnityEditor.SceneView.duringSceneGui += OnSceneGUI;
                unregister = () => { UnityEditor.SceneView.duringSceneGui -= OnSceneGUI; };
            }
            public static Camera LastActiveSceneViewCamera()
            {
                if (UnityEditor.SceneView.lastActiveSceneView == null) { return null; }
                return UnityEditor.SceneView.lastActiveSceneView.camera;
            }
            public static void RepaintAll() => UnityEditor.SceneView.RepaintAll();
        }

        public static class SceneVisibilityManager
        {
            public static void Hide(GameObject gameObject, bool includeDescendants) => UnityEditor.SceneVisibilityManager.instance.Hide(gameObject, includeDescendants);
        }

        public static class ShaderUtil
        {
            public static Shader CreateShaderAsset(string shaderCode) => UnityEditor.ShaderUtil.CreateShaderAsset(shaderCode);
        }
#else
        public static class EditorGUIUtility
        {
            public static Object Load(string path) => default;
        }

        public static class EditorUtility
        {
            public static bool DisplayDialog(string title, string message, string ok, string cancel) => default;
            public static bool DisplayDialog(string title, string message, string ok) => default;
            public static string OpenFilePanel(string title, string directory, string extension) => default;
            public static void SetDirty(Object target) { }
            public static int DisplayDialogComplex(string title, string message, string ok, string cancel, string alt) => default;
            public static void UnloadUnusedAssetsImmediate(bool includeMonoReferencesAsRoots) { }
        }

        public static class Undo
        {
            public static void RecordObject(Object objectToUndo, string name) { }
            public static void RegisterCreatedObjectUndo(Object objectToUndo, string name) { }
            public static void DestroyObjectImmediate(Object objectToUndo) => Object.DestroyImmediate(objectToUndo);
        }

        public static class Selection
        {
            public static GameObject activeGameObject { get; set; }
        }

        public static class EditorApplication
        {
            public static void RegisterUpdate(System.Action action, out System.Action unregister) => unregister = default;
            public static void RegisterEditModeChange(System.Action<bool> action, out System.Action unregister) => unregister = default;
        }

        public static class SceneView
        {
            public static void RegisterDuringSceneGui(System.Action<Object> action, out System.Action unregister) => unregister = default;
            public static Camera LastActiveSceneViewCamera() => null;
            public static void RepaintAll() { }
        }

        public static class SceneVisibilityManager
        {
            public static void Hide(GameObject gameObject, bool includeDescendants) { }
        }

        public static class ShaderUtil
        {
            public static Shader CreateShaderAsset(string shaderCode) => default;
        }
#endif
    }

    public static class SceneViewDelegate
    {
        public static string GetTitle(ScriptableObject sceneView)
        {
#if UNITY_EDITOR
            return (sceneView as UnityEditor.SceneView).titleContent.text;
#else
            throw new System.NotImplementedException("SceneViewDelegate.GetTitleContent is not implemented in non-editor builds.");
#endif
        }
    }
}
