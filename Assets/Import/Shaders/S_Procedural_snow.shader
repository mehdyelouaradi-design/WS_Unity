Shader "World of Zero/Snow Covered"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        [NoScaleOffset] _Metallic ("Metallic", 2D) = "white" {}
        [NoScaleOffset] [Normal] _Normal ("Normal", 2D) = "bump" {}
        [NoScaleOffset] _Height ("Height (non utilisé)", 2D) = "white" {}
        [NoScaleOffset] _Occlusion ("Occlusion", 2D) = "white" {}

        [NoScaleOffset] _SnowTex ("Snow Albedo (RGB)", 2D) = "white" {}
        _SnowDirection ("Snow Direction", Vector) = (0, 1, 0, 0)
        _SnowAmount ("Snow Amount", Range(0,1)) = 0.1
        _SnowSoftness ("Snow Edge Softness", Range(0,0.2)) = 0

        [Header(Voronoi)]
        _VoronoiScale ("Voronoi Scale", Float) = 8
        _VoronoiStrength ("Voronoi Strength", Range(0,1)) = 0.3
        _VoronoiMode ("Voronoi Mode (0 = distance, 1 = cellule)", Range(0,1)) = 0
        [Toggle(_VORONOI_WORLD)] _VoronoiWorld ("Voronoi en espace monde (XZ)", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
            "RenderPipeline" = "UniversalPipeline"
            "UniversalMaterialType" = "Lit"
        }
        LOD 200

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        TEXTURE2D(_MainTex);   SAMPLER(sampler_MainTex);
        TEXTURE2D(_SnowTex);
        TEXTURE2D(_Metallic);
        TEXTURE2D(_Normal);
        TEXTURE2D(_Height);
        TEXTURE2D(_Occlusion);

        CBUFFER_START(UnityPerMaterial)
            float4 _MainTex_ST;
            half4  _Color;
            float4 _SnowDirection;
            half   _SnowAmount;
            half   _SnowSoftness;
            half   _VoronoiScale;
            half   _VoronoiStrength;
            half   _VoronoiMode;
            half   _VoronoiWorld;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag

            #pragma shader_feature_local_fragment _VORONOI_WORLD

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float4 tangentOS  : TANGENT;
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                half3  normalWS   : TEXCOORD2;
                half4  tangentWS  : TEXCOORD3;
                half   fogFactor  : TEXCOORD4;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            float2 VoronoiHash(float2 p)
            {
                p = float2(dot(p, float2(127.1, 311.7)), dot(p, float2(269.5, 183.3)));
                return frac(sin(p) * 43758.5453);
            }

            float2 Voronoi(float2 uv, float scale)
            {
                float2 p = uv * scale;
                float2 cell = floor(p);
                float2 local = frac(p);

                float minDist = 8.0;
                float cellId = 0.0;

                [unroll]
                for (int y = -1; y <= 1; y++)
                {
                    [unroll]
                    for (int x = -1; x <= 1; x++)
                    {
                        float2 lattice = float2(x, y);
                        float2 rnd = VoronoiHash(cell + lattice);
                        float2 diff = lattice + rnd - local;
                        float d = dot(diff, diff);
                        if (d < minDist)
                        {
                            minDist = d;
                            cellId = rnd.x;
                        }
                    }
                }
                return float2(sqrt(minDist), cellId);
            }

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);

                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normInputs  = GetVertexNormalInputs(input.normalOS, input.tangentOS);

                output.positionCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                output.uv         = TRANSFORM_TEX(input.uv, _MainTex);
                output.normalWS   = normInputs.normalWS;
                output.tangentWS  = half4(normInputs.tangentWS, input.tangentOS.w * GetOddNegativeScale());
                output.fogFactor  = ComputeFogFactor(posInputs.positionCS.z);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);

                half3 normalTS = UnpackNormal(SAMPLE_TEXTURE2D(_Normal, sampler_MainTex, input.uv));
                half3 bitangent = input.tangentWS.w * cross(input.normalWS, input.tangentWS.xyz);
                half3x3 tbn = half3x3(input.tangentWS.xyz, bitangent, input.normalWS);
                half3 normalWS = NormalizeNormalPerPixel(TransformTangentToWorld(normalTS, tbn));

            #if defined(_VORONOI_WORLD)
                float2 voronoiUV = input.positionWS.xz;
            #else
                float2 voronoiUV = input.uv;
            #endif
                float2 vor = Voronoi(voronoiUV, _VoronoiScale);
                half voronoiValue = lerp(vor.x, vor.y, _VoronoiMode);

                float3 snowDir = _SnowDirection.xyz;
                snowDir = dot(snowDir, snowDir) > 1e-5 ? normalize(snowDir) : float3(0, 1, 0);

                half snowCoverage = (1.0h - dot(normalWS, snowDir)) * 0.5h;

                half threshold = saturate(_SnowAmount + (voronoiValue - 0.5h) * _VoronoiStrength);
                half softness = max(_SnowSoftness, 1e-4h);
                half snowStrength = 1.0h - smoothstep(threshold - softness, threshold, snowCoverage);

                snowStrength *= step(0.0001h, _SnowAmount);

                half4 c         = SAMPLE_TEXTURE2D(_MainTex,   sampler_MainTex, input.uv) * _Color;
                half4 snowColor = SAMPLE_TEXTURE2D(_SnowTex,   sampler_MainTex, input.uv) * _Color;
                half  metallic  = SAMPLE_TEXTURE2D(_Metallic,  sampler_MainTex, input.uv).r;
                half  occlusion = SAMPLE_TEXTURE2D(_Occlusion, sampler_MainTex, input.uv).r;


                SurfaceData surfaceData = (SurfaceData)0;
                surfaceData.albedo     = lerp(c.rgb, snowColor.rgb, snowStrength);
                surfaceData.metallic   = metallic;
                surfaceData.smoothness = 0.0h;
                surfaceData.occlusion  = occlusion;
                surfaceData.normalTS   = normalTS;
                surfaceData.alpha      = 1.0h;

                InputData inputData = (InputData)0;
                inputData.positionWS = input.positionWS;
                inputData.positionCS = input.positionCS;
                inputData.normalWS   = normalWS;
                inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                inputData.shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                inputData.fogCoord    = input.fogFactor;
                inputData.vertexLighting = half3(0, 0, 0);
                inputData.bakedGI     = SampleSH(normalWS);
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                inputData.shadowMask  = half4(1, 1, 1, 1);

                half4 color = UniversalFragmentPBR(inputData, surfaceData);
                color.rgb = MixFog(color.rgb, inputData.fogCoord);
                color.a = 1.0h;
                return color;
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }

            ZWrite On
            ZTest LEqual
            ColorMask 0

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);

                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS   = TransformObjectToWorldNormal(input.normalOS);

            #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                float3 lightDirectionWS = normalize(_LightPosition - positionWS);
            #else
                float3 lightDirectionWS = _LightDirection;
            #endif

                float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, lightDirectionWS));
            #if UNITY_REVERSED_Z
                positionCS.z = min(positionCS.z, UNITY_NEAR_CLIP_VALUE);
            #else
                positionCS.z = max(positionCS.z, UNITY_NEAR_CLIP_VALUE);
            #endif
                output.positionCS = positionCS;
                return output;
            }

            half4 frag(Varyings input) : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }

            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                return output;
            }

            half4 frag(Varyings input) : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            ZWrite On

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half3  normalWS   : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.normalWS   = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half3 normalWS = NormalizeNormalPerPixel(input.normalWS);
            #if defined(_GBUFFER_NORMALS_OCT)
                float2 octNormalWS = PackNormalOctQuadEncode(normalWS);
                float2 remapped = octNormalWS * 0.5 + 0.5;
                return half4(PackFloat2To888(remapped), 0.0);
            #else
                return half4(normalWS, 0.0);
            #endif
            }
            ENDHLSL
        }
    }
}
