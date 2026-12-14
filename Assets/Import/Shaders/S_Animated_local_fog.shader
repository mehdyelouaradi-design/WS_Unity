Shader "Custom/FogBoxAnimated"
{
    Properties
    {
        _FogColor ("Fog Color", Color) = (0.7, 0.75, 0.8, 1)
        _Density ("Density", Float) = 0.5
        _MaxOpacity ("Max Opacity", Range(0,1)) = 1
        _NoiseTex ("Noise Texture", 2D) = "white" {}
        _NoiseScale ("Noise Scale", Float) = 0.15
        _Speed ("Scroll Speed", Vector) = (0.03, 0.01, 0, 0)
        _NoiseContrast ("Noise Contrast", Range(0.5, 4)) = 1.5
        _EdgeSoftness ("Edge Softness", Range(0.001, 0.5)) = 0.2
        [IntRange] _Steps ("Steps", Range(4, 32)) = 16
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest Always
            Cull Front

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            TEXTURE2D(_NoiseTex);
            SAMPLER(sampler_NoiseTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _FogColor;
                float _Density;
                float _MaxOpacity;
                float _NoiseScale;
                float4 _Speed;
                float _NoiseContrast;
                float _EdgeSoftness;
                float _Steps;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionWS = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionCS = TransformWorldToHClip(OUT.positionWS);
                return OUT;
            }

            
            float SampleNoise(float3 p)
            {
                float t = _Time.y;
                float2 uvA = p.xz * _NoiseScale + _Speed.xy * t;
                float2 uvB = p.yx * _NoiseScale * 0.8 - _Speed.xy * t * 0.7 + 0.37;
                float a = SAMPLE_TEXTURE2D_LOD(_NoiseTex, sampler_NoiseTex, uvA, 0).r; 
                float b = SAMPLE_TEXTURE2D_LOD(_NoiseTex, sampler_NoiseTex, uvB, 0).r; 
                return saturate(pow(a * b * 2.0, _NoiseContrast));
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 camPosWS = _WorldSpaceCameraPos;
                float3 toFrag   = IN.positionWS - camPosWS;
                float  fragDist = length(toFrag);
                float3 dirWS    = toFrag / fragDist;

                float2 uv = IN.positionCS.xy / _ScaledScreenParams.xy;
                float sceneEyeDepth = LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams);
                float fragEyeDepth  = -TransformWorldToView(IN.positionWS).z;
                float sceneDist     = fragDist * (sceneEyeDepth / fragEyeDepth);

                float3 ro = TransformWorldToObject(camPosWS);
                float3 rd = TransformWorldToObjectDir(dirWS, false);
                float3 invRd = 1.0 / rd;
                float3 t0 = (-0.5 - ro) * invRd;
                float3 t1 = ( 0.5 - ro) * invRd;
                float3 tmin = min(t0, t1);
                float3 tmax = max(t0, t1);
                float tEnter = max(max(tmin.x, tmin.y), max(tmin.z, 0.0));
                float tExit  = min(min(tmax.x, tmax.y), tmax.z);
                tExit = min(tExit, sceneDist);

                float thickness = tExit - tEnter;
                if (thickness <= 0.0) return half4(0, 0, 0, 0);

                
                int steps = (int)_Steps;
                float stepLen = thickness / steps;

                
                float jitter = frac(52.9829189 * frac(dot(IN.positionCS.xy, float2(0.06711056, 0.00583715))));

                float accum = 0.0;
                [loop]
                for (int i = 0; i < steps; i++)
                {
                    float t = tEnter + (i + jitter) * stepLen;
                    float3 posWS = camPosWS + dirWS * t;

                    
                    float3 posOS = ro + rd * t;
                    float edge = 0.5 - max(abs(posOS.x), max(abs(posOS.y), abs(posOS.z)));
                    float fade = saturate(edge / _EdgeSoftness);

                    accum += SampleNoise(posWS) * fade;
                }

                float opticalDepth = accum * stepLen * _Density;
                float alpha = (1.0 - exp(-opticalDepth)) * _MaxOpacity;
                return half4(_FogColor.rgb, alpha);
            }
            ENDHLSL
        }
    }
}