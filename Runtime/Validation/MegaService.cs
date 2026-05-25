//================================================================================================================================
//
//  Copyright (c) 2020-2025 VisionStar Information Technology (Shanghai) Co., Ltd. All Rights Reserved.
//  EasyAR is the registered trademark or trademark of VisionStar Information Technology (Shanghai) Co., Ltd in China
//  and other countries for the augmented reality technology developed by VisionStar Information Technology (Shanghai) Co., Ltd.
//
//================================================================================================================================

using System;

namespace EasyAR.Mega.Validation
{
    public sealed class ServiceData
    {
        public ServiceType Type;
        public string ServerAddress;
        public string APIKey;
        public string APISecret;
        public string AppID;

        public enum ServiceType
        {
            Block,
            Landmark,
        }
    }

    public enum MegaDumpStatus
    {
        None,
        Info,
        Warning,
        Error,
    }

    public class MegaServiceResponse
    {
        public DateTime Time { get; private set; }
        public bool IsFound { get; private set; }
        public bool IsError { get; private set; }
        public string ErrorMessage { get; private set; }
        public bool IsFilter { get; private set; }

#if EASYAR_ENABLE_SENSE
        public MegaServiceResponse(easyar.MegaLocalizationResponse response)
        {
            Time = DateTime.Now;
            IsFound = response.Status == easyar.MegaTrackerLocalizationStatus.Found;
            IsError = response.Status != easyar.MegaTrackerLocalizationStatus.Found && response.Status != easyar.MegaTrackerLocalizationStatus.NotFound && response.Status != easyar.MegaTrackerLocalizationStatus.WakingUp && response.Status != easyar.MegaTrackerLocalizationStatus.MissingSpotVersionId;
            ErrorMessage = response.ErrorMessage.OnSome ? response.ErrorMessage.Value : null;
        }
        public MegaServiceResponse(easyar.MegaLandmarkFilterResponse response)
        {
            Time = DateTime.Now;
            IsFound = response.Status == easyar.MegaLandmarkFilterStatus.Found;
            IsError = response.Status != easyar.MegaLandmarkFilterStatus.Found && response.Status != easyar.MegaLandmarkFilterStatus.NotFound && response.Status != easyar.MegaLandmarkFilterStatus.WakingUp;
            ErrorMessage = response.ErrorMessage.OnSome ? response.ErrorMessage.Value : null;
            IsFilter = true;
        }
#endif
    }
}
