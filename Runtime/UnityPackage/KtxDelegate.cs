//================================================================================================================================
//
//  Copyright (c) 2020-2025 VisionStar Information Technology (Shanghai) Co., Ltd. All Rights Reserved.
//  EasyAR is the registered trademark or trademark of VisionStar Information Technology (Shanghai) Co., Ltd in China
//  and other countries for the augmented reality technology developed by VisionStar Information Technology (Shanghai) Co., Ltd.
//
//================================================================================================================================


using System.Threading.Tasks;
using UnityEngine;

namespace EasyAR.Mega
{
    public enum KtxLoaderErrorCode
    {
        Success,
        UnsupportedVersion,
        UnsupportedFormat,
        FormatUnsupportedBySystem,
        NotSuperCompressed,
        OpenUriFailed,
        LoadingFailed,
        TranscodeFailed,
        InvalidLayer,
        InvalidLevel,
        InvalidFace,
        InvalidSlice,
        EasyARKTXNotEnabled
    }

    public class KtxDelegate
    {
#if EASYAR_ENABLE_KTX
        private KtxUnity.KtxTexture ktxLoader = new KtxUnity.KtxTexture();
        public async Task<KtxTextureResult> LoadFromUrl(string url, bool linear = false, uint layer = 0u, uint faceSlice = 0u, uint mipLevel = 0u, bool mipChain = true)
        {
            var ktxRes = await ktxLoader.LoadFromUrl(url, linear, layer, faceSlice, mipLevel, mipChain);
            return new KtxTextureResult(ktxRes.texture, ktxRes.errorCode);
        }
#else
        public async Task<KtxTextureResult> LoadFromUrl(string url, bool linear = false, uint layer = 0u, uint faceSlice = 0u, uint mipLevel = 0u, bool mipChain = true)
        {
            return default;
        }
#endif
    }

    public class KtxTextureResult
    {
        public Texture2D texture = null;
        public KtxLoaderErrorCode errorCode = KtxLoaderErrorCode.EasyARKTXNotEnabled;
#if EASYAR_ENABLE_KTX
        public KtxTextureResult(Texture2D tex, KtxUnity.ErrorCode ktxErrorCode)
        {
            this.texture = tex;
            this.errorCode = (KtxLoaderErrorCode)ktxErrorCode;
        }
#endif
    }
}
