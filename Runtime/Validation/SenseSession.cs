//================================================================================================================================
//
//  Copyright (c) 2020-2025 VisionStar Information Technology (Shanghai) Co., Ltd. All Rights Reserved.
//  EasyAR is the registered trademark or trademark of VisionStar Information Technology (Shanghai) Co., Ltd in China
//  and other countries for the augmented reality technology developed by VisionStar Information Technology (Shanghai) Co., Ltd.
//
//================================================================================================================================

#if EASYAR_ENABLE_SENSE
using easyar;
#endif
using EasyAR.Mega.Scene;
using System;
using UnityEngine;
using System.Linq;

namespace EasyAR.Mega.Validation
{
    public static class SenseSession
    {
#if EASYAR_ENABLE_SENSE
        public static MonoBehaviour CreateSession(ServiceData service, BlockRootController root, string eifPath, Action<Camera> onSessionReady, Action<MegaServiceResponse> onServiceResponse, Action onSessionUpdate)
        {
            foreach (var s in ObjectUtil.FindObjectsByType<ARSession>())
            {
                s.gameObject.SetActive(false);
                Debug.LogWarning($"disable ARSession {s} from Mega Studio");
            }

            var go = new GameObject("EasyAR.Sense.ARSession_" + Guid.NewGuid().ToString(), typeof(ARSession));
            var session = go.GetComponent<ARSession>();

            GameObject megaTrackerGo = new GameObject(ARSessionFactory.DefaultName<MegaTrackerFrameFilter>(), typeof(MegaTrackerFrameFilter));
            megaTrackerGo.transform.parent = go.transform;
            var megaTracker = megaTrackerGo.GetComponent<MegaTrackerFrameFilter>();
            megaTracker.BlockHolder.MultiBlock = BlockHolder.MultiBlockStrategy.EditMode;
            megaTracker.BlockHolder.BlockRoot = root;
            megaTracker.MinInputFrameLevel = MegaInputFrameLevel.ZeroDof;

            megaTracker.ServiceType = service.Type == ServiceData.ServiceType.Block ? MegaApiType.Block : MegaApiType.Landmark;
            megaTracker.ServiceAccessSource = MegaServiceAccessSourceType.APIKey;
            megaTracker.ServiceAccessData = new APIKeyAccessData
            {
                ServerAddress = service.ServerAddress,
                APIKey = service.APIKey,
                APISecret = service.APISecret,
                AppID = service.AppID
            };

            megaTracker.LocalizationRespond += (response) =>
            {
                onServiceResponse?.Invoke(new MegaServiceResponse(response));
            };

            session.Diagnostics.MessageOutput.SessionDump = DiagnosticsController.SessionDumpOutputMode.None;
            session.Diagnostics.IsValidateFrame = true;
            session.Diagnostics.IsExternalTool = true;
#if UNITY_EDITOR
            UnityEditor.EditorUtility.DisplayDialog("Notice",
                "Mega Studio is running (Editor only) instead of your application. Please disable validation tool from Mega Studio if you want to run your own app." + Environment.NewLine +
                    Environment.NewLine +
                "MegaStudio（仅编辑器有效）而不是你的应用在运行。如果需要运行你自己的应用，请在MegaStudio中关闭验证工具。"
                , "OK");
#endif

            var player = session.GetComponent<FramePlayer>();
            player.FilePathType = WritablePathType.Absolute;
            player.FilePath = eifPath;

            session.StateChanged += (state) =>
            {
                if (state == ARSession.SessionState.Ready) { onSessionReady?.Invoke(session.Assembly.Camera); }
            };

            session.PostSessionUpdate += () => onSessionUpdate?.Invoke();

            return session;
        }

        public static void Filter(MonoBehaviour component, string spotID, Action<MegaServiceResponse> onServiceResponse)
        {
            var session = ConvertToSession(component);
            if (!session) { return; }
            if (session.Assembly == null) { return; }

            var filter = session.Assembly.FrameFilters.Where(filter => filter is MegaTrackerFrameFilter megaTracker && megaTracker.LandmarkFilter.OnSome).FirstOrDefault();
            if (!filter) { return; }
            ((MegaTrackerFrameFilter)filter).LandmarkFilter.Value.FilterBySpotId(spotID, (response) =>
            {
                onServiceResponse?.Invoke(new MegaServiceResponse(response));
            });
        }

        public static (string message, MegaDumpStatus status, Color color) DumpSessionAndResponse(MonoBehaviour component, MegaServiceResponse response, byte minAlpha)
        {
            var message = string.Empty;
            var status = MegaDumpStatus.None;
            var color = new Color32(0, 0, 0, minAlpha);

            var session = ConvertToSession(component);
            if (!session) { return (message, status, color); }

            if (session)
            {
                message += session.Diagnostics.DumpSessionLite();
            }
            message += Environment.NewLine + $"Server response time: " + (response != null ? $"{response.Time:HH:mm:ss.fff}" : "-") + Environment.NewLine;

            if (response != null)
            {
                var t = 1 - Mathf.Clamp((float)(DateTime.Now - response.Time).TotalSeconds / 5, 0, 1);
                var alpha = minAlpha / 255f + (200 - minAlpha) / 255f * t;
                if (response.IsError || !string.IsNullOrEmpty(response.ErrorMessage))
                {
                    status = MegaDumpStatus.Error;
                    color = new Color32(255, 0, 0, minAlpha);
                }
                else if (response.IsFound)
                {
                    if ((session.TrackingStatus.OnSome && session.TrackingStatus != MotionTrackingStatus.NotTracking) || response.IsFilter)
                    {
                        status = MegaDumpStatus.Info;
                        color = new Color(134 / 255f * t, t, 0, alpha);
                    }
                    else
                    {
                        status = MegaDumpStatus.Warning;
                        color = new Color(t, 134 / 255f * t, 0, alpha);
                    }
                }
                else
                {
                    status = MegaDumpStatus.None;
                    color = new Color(t, t, t, alpha);
                }
            }
            return (message, status, color);
        }

        public static bool ResetMegaTracker(MonoBehaviour component)
        {
            var session = ConvertToSession(component);
            if (!session) { return false; }
            if (session.Assembly == null) { return false; }
            var success = false;
            foreach (var filter in session.Assembly.FrameFilters)
            {
                if (filter is MegaTrackerFrameFilter megaTracker)
                {
                    megaTracker.ResetTracker();
                    success = true;
                }
            }
            return success;
        }

        public static string GetFramePlayerFilePath(MonoBehaviour component)
        {
            var session = ConvertToSession(component);
            if (!session) { return null; }
            if (session && session.Assembly != null && session.Assembly.FrameSource is FramePlayer player)
            {
                return player.FilePath;
            }
            return null;
        }

        public static bool ShowCameraImage(MonoBehaviour component, bool on)
        {
            var session = ConvertToSession(component);
            if (!session) { return false; }
            var imageRenderer = session.GetComponent<CameraImageRenderer>();
            if (!imageRenderer) { return false; }
            imageRenderer.enabled = on;
            return true;
        }

        public static bool SetSessionDump(MonoBehaviour component, bool on)
        {
            var session = ConvertToSession(component);
            if (!session) { return false; }
            session.Diagnostics.MessageOutput.SessionDump = on ? DiagnosticsController.SessionDumpOutputMode.UI : DiagnosticsController.SessionDumpOutputMode.None;
            return true;
        }

        public static bool SetTrackerLocalization(MonoBehaviour component, bool on)
        {
            var session = ConvertToSession(component);
            if (!session) { return false; }

            var megaTracker = session.GetComponentInChildren<MegaTrackerFrameFilter>();
            if (!megaTracker) { return false; }

            megaTracker.EnableLocalization = on;
            return true;
        }

        private static ARSession ConvertToSession(MonoBehaviour component)
        {
            if (!component) { return null; }
            if (!(component is ARSession session)) { return null; }
            return session;
        }
#else
        public static MonoBehaviour CreateSession(ServiceData service, BlockRootController root, string eifPath, Action<Camera> onSessionReady, Action<MegaServiceResponse> onServiceResponse, Action onSessionUpdate) => default;
        public static (string message, MegaDumpStatus status, Color color) DumpSessionAndResponse(MonoBehaviour component, MegaServiceResponse response, byte minAlpha) => default;
        public static bool ResetMegaTracker(MonoBehaviour component) => default;
        public static string GetFramePlayerFilePath(MonoBehaviour component) => default;
        public static bool ShowCameraImage(MonoBehaviour component, bool on) => default;
        public static bool SetSessionDump(MonoBehaviour component, bool on) => default;
        public static bool SetTrackerLocalization(MonoBehaviour component, bool on) => default;
        public static void Filter(MonoBehaviour component, string spotID, Action<MegaServiceResponse> onServiceResponse) { }
#endif
    }
}
