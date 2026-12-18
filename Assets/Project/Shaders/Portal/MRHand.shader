Shader "MRHand"
{
    Properties
    {
        _Visibility ("_Visibility", Float) = 1
        _TipGlow ("_TipGlow", Float) = 1
        _MainTex ("_MainTex", 2D) = "black" {}
        _Grid ("_Grid", 2D) = "black" {}
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "Queue" = "Geometry-1"
            "RenderPipeline" = "UniversalPipeline"
        }

        HLSLINCLUDE
        #define DISSOLVE_PLANE_ON 1
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Assets/Project/Shaders/Includes/Dissolve.hlsl"

        struct Attributes
        {
            float4 positionOS   : POSITION;
            float3 normalOS     : NORMAL;
            float2 uv           : TEXCOORD0;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        struct Varyings
        {
            float4 positionCS   : SV_POSITION;
            float4 positionWS   : TEXCOORD0;
            half4  color        : TEXCOORD1;
            float3 normalWS     : TEXCOORD2;
            float3 viewDirWS    : TEXCOORD3;
            float2 uv           : TEXCOORD4;
            UNITY_VERTEX_OUTPUT_STEREO
        };

        TEXTURE2D(_MainTex);        SAMPLER(sampler_MainTex);
        TEXTURE2D(_Grid);           SAMPLER(sampler_Grid);

        CBUFFER_START(UnityPerMaterial)			
            float _Visibility;
            float _TipGlow;
        CBUFFER_END

        Varyings vert(Attributes input)
        {
            Varyings output = (Varyings)0;
            UNITY_SETUP_INSTANCE_ID(input);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

            VertexPositionInputs vertexInput = GetVertexPositionInputs(input.positionOS.xyz);
            VertexNormalInputs normalInput = GetVertexNormalInputs(input.normalOS);

            output.positionCS = vertexInput.positionCS;
            output.positionWS = float4(vertexInput.positionWS, 1.0);
            
            output.color = SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_MainTex, input.uv, 0);
            
            output.normalWS = normalInput.normalWS;
            output.viewDirWS = GetWorldSpaceNormalizeViewDir(vertexInput.positionWS);
            output.uv = input.uv;
            
            return output;
        }

        void DoClip(Varyings i, out float f)
        {                
            float4 _;
            DissolvePlane_float(i.positionWS.xyz, _);
            f = abs(dot(normalize(i.normalWS), normalize(i.viewDirWS)));
            f *= f * f;
            clip(_Visibility - f + 1);
        }

        ENDHLSL

        Pass
        {
            Name "Depth"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            ZWrite On
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ DISSOLVE_ON

            half4 frag(Varyings i) : SV_Target
            {
                float f;
                DoClip(i, f);
                return 0;
            }   
            ENDHLSL     
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha, OneMinusDstAlpha One

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ DISSOLVE_ON

            half4 frag(Varyings i) : SV_Target
            {
                float f;
                DoClip(i, f);

                float c = saturate(1 - abs(_Visibility - f));                
                half4 grid = SAMPLE_TEXTURE2D(_Grid, sampler_Grid, i.uv);

                float glow = i.color.g;
                glow *= glow * glow * _TipGlow;

                float alpha = c + glow * saturate(_Visibility);

                return half4((grid.rgb + glow) * alpha, alpha);
            }
            ENDHLSL
        }
    }
}