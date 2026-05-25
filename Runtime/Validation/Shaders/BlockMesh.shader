//================================================================================================================================
//
//  Copyright (c) 2015-2025 VisionStar Information Technology (Shanghai) Co., Ltd. All Rights Reserved.
//  EasyAR is the registered trademark or trademark of VisionStar Information Technology (Shanghai) Co., Ltd in China
//  and other countries for the augmented reality technology developed by VisionStar Information Technology (Shanghai) Co., Ltd.
//
//================================================================================================================================

Shader "EasyAR/Mega/Validation/BlockMesh"
{
    Properties
    {
        _MainTex("Texture", 2D) = "white" {}
        _Color("Main Color", Color) = (1,1,1,1)
        _DepthTexture("DepthTexture", 2D) = "withe"{}
    }

    SubShader
    {
        Tags { "Tag" = "DenseSpatialMap" }

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite On
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 pos : SV_POSITION;
                float4 duv : TEXCOORD1;
                float4 worldPos : COLOR0;
                float4 viewPos : COLOR1;
            };

            fixed4 _Color;
            sampler2D_float _DepthTexture;
            sampler2D _MainTex;
            float4 _MainTex_ST;
            v2f vert(appdata v)
            {
                v2f o;
                UNITY_INITIALIZE_OUTPUT(v2f, o);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldPos = mul(UNITY_MATRIX_M, v.vertex);
                o.viewPos = mul(UNITY_MATRIX_V, o.worldPos);
                o.pos = mul(UNITY_MATRIX_P, o.viewPos);
                o.duv = ComputeGrabScreenPos(o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.duv.xy / i.duv.w;
#if UNITY_UV_STARTS_AT_TOP
                uv.y = 1.0 - uv.y;
#endif
                if (_ProjectionParams.x < 0)
                {
                    uv.y = 1.0 - uv.y;
                }
                float4 depth_rgba = tex2D(_DepthTexture, uv);
                float depth = DecodeFloatRGBA(depth_rgba);

                if (_Color.a != 1 && length(i.viewPos.xyz) * 0.000001 - depth >= 0.005 * 0.000001)
                {
                    discard;
                }

                fixed4 col = fixed4(tex2D(_MainTex, i.uv).rgb, _Color.a);
                return col;
            }
            ENDCG
        }
    }
}
