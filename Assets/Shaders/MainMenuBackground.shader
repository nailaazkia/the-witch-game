// Custom UI shader for animated main menu background.
// Supports:
//   - Hair wind waving (mask Red channel)
//   - Eye blinking via vertical UV shift (mask Green channel)
// Compatible with Unity UI Canvas (similar to UI/Default).
Shader "UI/MainMenuBackground"
{
    Properties
    {
        [PerRendererData] _MainTex ("Main Texture", 2D) = "white" {}
        _MaskTex ("Mask Texture (R=Hair, G=Eyes)", 2D) = "black" {}
        _Color ("Tint", Color) = (1,1,1,1)

        // --- Wind parameters ---
        _WindSpeed ("Wind Speed", Range(0.1, 5.0)) = 1.2
        _WindStrength ("Wind Strength (Horizontal)", Range(0.0, 0.03)) = 0.008
        _WindStrengthY ("Wind Strength (Vertical)", Range(0.0, 0.015)) = 0.003
        _WindFrequency ("Wind Frequency", Range(0.5, 8.0)) = 2.5

        // --- Blink parameters ---
        _Blink ("Blink Amount", Range(0.0, 1.0)) = 0.0
        _BlinkStrength ("Blink Strength (UV Shift)", Range(0.0, 0.06)) = 0.035

        // --- UI stencil support ---
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "Default"

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            sampler2D _MaskTex;
            fixed4 _Color;
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;
            float4 _MainTex_ST;

            // Wind
            float _WindSpeed;
            float _WindStrength;
            float _WindStrengthY;
            float _WindFrequency;

            // Blink
            float _Blink;
            float _BlinkStrength;

            v2f vert(appdata_t v)
            {
                v2f OUT;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
                OUT.worldPosition = v.vertex;
                OUT.vertex = UnityObjectToClipPos(v.vertex);
                OUT.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
                OUT.color = v.color * _Color;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                float2 uv = IN.texcoord;

                // Sample the mask texture at the original, undistorted UV
                fixed4 mask = tex2D(_MaskTex, uv);
                float hairMask = mask.r;   // Red channel = hair region
                float eyeMask  = mask.g;   // Green channel = eye region

                // --- Hair wind waving ---
                // Multi-layered sine waves for organic, natural motion
                float t = _Time.y * _WindSpeed;

                // Primary wave: large, slow sweep
                float waveX = sin(t + uv.y * _WindFrequency * 6.2832) * _WindStrength;

                // Secondary wave: faster, smaller, offset phase for complexity
                waveX += sin(t * 1.7 + uv.y * _WindFrequency * 1.5 * 6.2832 + 1.3) * _WindStrength * 0.4;

                // Tertiary wave: even faster micro-detail
                waveX += sin(t * 2.9 + uv.y * _WindFrequency * 2.3 * 6.2832 + 3.7) * _WindStrength * 0.15;

                // Vertical wave (much subtler, creates a gentle up-down sway)
                float waveY = cos(t * 0.8 + uv.x * _WindFrequency * 6.2832 + 0.5) * _WindStrengthY;
                waveY += cos(t * 1.5 + uv.x * _WindFrequency * 1.8 * 6.2832 + 2.1) * _WindStrengthY * 0.3;

                // Apply hair distortion weighted by the mask (smooth falloff via Gaussian blur)
                uv.x += waveX * hairMask;
                uv.y += waveY * hairMask;

                // --- Eye blinking ---
                // Shift UVs downward in the eye region to "close" the eyelid
                // _Blink goes from 0 (open) to 1 (closed) and back, controlled by C# script
                uv.y -= _Blink * _BlinkStrength * eyeMask;

                // Sample the main texture at the distorted UV
                half4 color = (tex2D(_MainTex, uv) + _TextureSampleAdd) * IN.color;

                #ifdef UNITY_UI_CLIP_RECT
                color.a *= UnityGet2DClipping(IN.worldPosition.xy, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(color.a - 0.001);
                #endif

                return color;
            }
            ENDCG
        }
    }
}
