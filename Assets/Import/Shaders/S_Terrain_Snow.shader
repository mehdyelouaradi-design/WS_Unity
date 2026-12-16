// Shader de terrain URP (Unity 6.3 / URP 17.3) : reprend les 4 premiers layers du terrain
// et ajoute de la neige sur les surfaces orientées vers le haut, avec Voronoi + normal map de neige.
// Il réutilise TerrainLitInput.hlsl / TerrainLitPasses.hlsl du package URP installé.
Shader "World of Zero/Terrain Snow"
{
    Properties
    {
        [Header(Snow)]
        _SnowColor ("Snow Color", Color) = (1,1,1,1)
        [NoScaleOffset] _SnowTex ("Snow Albedo (RGB)", 2D) = "white" {}
        [NoScaleOffset] [Normal] _SnowNormal ("Snow Normal Map", 2D) = "bump" {}
        _SnowNormalScale ("Snow Normal Scale", Range(0, 2)) = 1
        _SnowTiling ("Snow Tiling (répétitions / mètre)", Float) = 0.2
        _SnowSmoothness ("Snow Smoothness", Range(0, 1)) = 0.35
        _SnowDirection ("Snow Direction", Vector) = (0, 1, 0, 0)
        _SnowMaxSlope ("Snow Max Slope (degrés)", Range(0, 90)) = 35
        _SnowSoftness ("Snow Edge Softness", Range(0, 0.5)) = 0.1
        _SnowMinHeight ("Snow Min Altitude (mètres monde)", Float) = -1000
        _SnowHeightFade ("Snow Altitude Fade (mètres)", Float) = 10

        [Header(Zones sans neige (layers du terrain))]
        [Toggle] _NoSnowLayer0 ("Layer 0 sans neige", Float) = 0
        [Toggle] _NoSnowLayer1 ("Layer 1 sans neige", Float) = 0
        [Toggle] _NoSnowLayer2 ("Layer 2 sans neige", Float) = 0
        [Toggle] _NoSnowLayer3 ("Layer 3 sans neige", Float) = 0

        [Header(Voronoi)]
        _VoronoiScale ("Voronoi Scale (cellules / mètre)", Float) = 0.12
        _VoronoiStrength ("Voronoi Strength", Range(0, 1)) = 0.3
        _VoronoiMode ("Voronoi Mode (0 = distance, 1 = cellule)", Range(0, 1)) = 0
        _VoronoiTint ("Voronoi Cell Tint", Range(0, 1)) = 0.1

        // --- Propriétés remplies automatiquement par le moteur de terrain ---
        [HideInInspector] [PerRendererData] _NumLayersCount ("Total Layer Count", Float) = 1.0
        [HideInInspector] _Control ("Control (RGBA)", 2D) = "red" {}
        [HideInInspector] _Splat3 ("Layer 3 (A)", 2D) = "grey" {}
        [HideInInspector] _Splat2 ("Layer 2 (B)", 2D) = "grey" {}
        [HideInInspector] _Splat1 ("Layer 1 (G)", 2D) = "grey" {}
        [HideInInspector] _Splat0 ("Layer 0 (R)", 2D) = "grey" {}
        [HideInInspector] _Normal3 ("Normal 3 (A)", 2D) = "bump" {}
        [HideInInspector] _Normal2 ("Normal 2 (B)", 2D) = "bump" {}
        [HideInInspector] _Normal1 ("Normal 1 (G)", 2D) = "bump" {}
        [HideInInspector] _Normal0 ("Normal 0 (R)", 2D) = "bump" {}
        [HideInInspector] _Mask3 ("Mask 3 (A)", 2D) = "grey" {}
        [HideInInspector] _Mask2 ("Mask 2 (B)", 2D) = "grey" {}
        [HideInInspector] _Mask1 ("Mask 1 (G)", 2D) = "grey" {}
        [HideInInspector] _Mask0 ("Mask 0 (R)", 2D) = "grey" {}
        [HideInInspector][Gamma] _Metallic0 ("Metallic 0", Range(0.0, 1.0)) = 0.0
        [HideInInspector][Gamma] _Metallic1 ("Metallic 1", Range(0.0, 1.0)) = 0.0
        [HideInInspector][Gamma] _Metallic2 ("Metallic 2", Range(0.0, 1.0)) = 0.0
        [HideInInspector][Gamma] _Metallic3 ("Metallic 3", Range(0.0, 1.0)) = 0.0
        [HideInInspector] _Smoothness0 ("Smoothness 0", Range(0.0, 1.0)) = 0.5
        [HideInInspector] _Smoothness1 ("Smoothness 1", Range(0.0, 1.0)) = 0.5
        [HideInInspector] _Smoothness2 ("Smoothness 2", Range(0.0, 1.0)) = 0.5
        [HideInInspector] _Smoothness3 ("Smoothness 3", Range(0.0, 1.0)) = 0.5
        [HideInInspector] _MainTex ("BaseMap (RGB)", 2D) = "grey" {}
        [HideInInspector] _BaseColor ("Main Color", Color) = (1,1,1,1)
        [HideInInspector] _TerrainHolesTexture ("Holes Map (RGB)", 2D) = "white" {}
    }

    HLSLINCLUDE
    #pragma multi_compile_fragment __ _ALPHATEST_ON
    ENDHLSL

    SubShader
    {
        Tags
        {
            "Queue" = "Geometry-100"
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "UniversalMaterialType" = "Lit"
            "IgnoreProjector" = "False"
            "TerrainCompatible" = "True"
        }

        // ------------------------------------------------------------
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma target 3.5

            #pragma vertex SplatmapVert
            #pragma fragment SnowSplatmapFragment

            #define _METALLICSPECGLOSSMAP 1
            #define _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A 1

            // On force la normal map et la normale per-pixel : la normal map de neige
            // doit marcher même si aucun layer du terrain n'a de normal map.
            #define _NORMALMAP 1
            #define _TERRAIN_INSTANCED_PERPIXEL_NORMAL 1

            // -------------------------------------
            // Universal Pipeline keywords (identiques au Terrain Lit d'URP 17.3)
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ LIGHTMAP_SHADOW_MIXING
            #pragma multi_compile _ SHADOWS_SHADOWMASK
            #pragma multi_compile _ _LIGHT_LAYERS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile _ EVALUATE_SH_MIXED EVALUATE_SH_VERTEX
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_ATLAS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _SCREEN_SPACE_IRRADIANCE
            #pragma multi_compile_fragment _ _DBUFFER_MRT1 _DBUFFER_MRT2 _DBUFFER_MRT3
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #include_with_pragmas "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRenderingKeywords.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"

            // -------------------------------------
            // Unity defined keywords
            #pragma multi_compile _ DIRLIGHTMAP_COMBINED
            #pragma multi_compile _ LIGHTMAP_ON
            #pragma multi_compile_fragment _ LIGHTMAP_BICUBIC_SAMPLING
            #pragma multi_compile_fragment _ REFLECTION_PROBE_ROTATION
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ProbeVolumeVariants.hlsl"
            #pragma multi_compile _ DYNAMICLIGHTMAP_ON
            #pragma multi_compile_fragment _ DEBUG_DISPLAY
            #pragma multi_compile_instancing
            #pragma instancing_options assumeuniformscaling nomatrices nolightprobe nolightmap

            #pragma shader_feature_local_fragment _MASKMAP

            #if USE_DYNAMIC_BRANCH_FOG_KEYWORD && SHADER_API_VULKAN && SHADER_API_MOBILE
            #define SKIP_SHADOWS_LIGHT_INDEX_CHECK 1
            #endif

            #include "Packages/com.unity.render-pipelines.universal/Shaders/Terrain/TerrainLitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/Terrain/TerrainLitPasses.hlsl"

            // ---------------- Paramètres de la neige ----------------
            // Déclarés hors CBUFFER : le terrain n'utilise de toute façon pas le SRP Batcher.
            TEXTURE2D(_SnowTex);     SAMPLER(sampler_SnowTex);
            TEXTURE2D(_SnowNormal);

            half4  _SnowColor;
            half   _SnowNormalScale;
            float  _SnowTiling;
            half   _SnowSmoothness;
            float4 _SnowDirection;
            float  _SnowMaxSlope;
            float  _SnowSoftness;
            float  _SnowMinHeight;
            float  _SnowHeightFade;

            half   _NoSnowLayer0, _NoSnowLayer1, _NoSnowLayer2, _NoSnowLayer3;

            float  _VoronoiScale;
            half   _VoronoiStrength;
            half   _VoronoiMode;
            half   _VoronoiTint;

            // ---------------- Voronoi ----------------
            float2 VoronoiHash(float2 p)
            {
                p = float2(dot(p, float2(127.1, 311.7)), dot(p, float2(269.5, 183.3)));
                return frac(sin(p) * 43758.5453);
            }

            // x = distance au point le plus proche (F1), y = identifiant aléatoire de la cellule (0-1)
            float2 Voronoi(float2 p)
            {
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

            // ---------------- Fragment : terrain + neige ----------------
            void SnowSplatmapFragment(
                Varyings IN
                , out half4 outColor : SV_Target0
            #ifdef _WRITE_RENDERING_LAYERS
                , out uint outRenderingLayers : SV_Target1
            #endif
                )
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(IN);
            #ifdef _ALPHATEST_ON
                ClipHoles(IN.uvMainAndLM.xy);
            #endif

                half3 normalTS = half3(0.0h, 0.0h, 1.0h);

                // --- Layers du terrain (identique au Terrain Lit d'URP)
                half4 hasMask = half4(_LayerHasMask0, _LayerHasMask1, _LayerHasMask2, _LayerHasMask3);
                half4 masks[4];
                ComputeMasks(masks, hasMask, IN);

                float2 splatUV = (IN.uvMainAndLM.xy * (_Control_TexelSize.zw - 1.0f) + 0.5f) * _Control_TexelSize.xy;
                half4 splatControl = SAMPLE_TEXTURE2D(_Control, sampler_Control, splatUV);

                half alpha = dot(splatControl, 1.0h);

                half weight;
                half4 mixedDiffuse;
                half4 defaultSmoothness;
                SplatmapMix(IN.uvMainAndLM, IN.uvSplat01, IN.uvSplat23, splatControl, weight, mixedDiffuse, defaultSmoothness, normalTS);
                half3 albedo = mixedDiffuse.rgb;

                half4 defaultMetallic = half4(_Metallic0, _Metallic1, _Metallic2, _Metallic3);
                half4 defaultOcclusion = half4(_MaskMapRemapScale0.g, _MaskMapRemapScale1.g, _MaskMapRemapScale2.g, _MaskMapRemapScale3.g) +
                                         half4(_MaskMapRemapOffset0.g, _MaskMapRemapOffset1.g, _MaskMapRemapOffset2.g, _MaskMapRemapOffset3.g);

                half4 maskSmoothness = half4(masks[0].a, masks[1].a, masks[2].a, masks[3].a);
                defaultSmoothness = lerp(defaultSmoothness, maskSmoothness, hasMask);
                half smoothness = dot(splatControl, defaultSmoothness);

                half4 maskMetallic = half4(masks[0].r, masks[1].r, masks[2].r, masks[3].r);
                defaultMetallic = lerp(defaultMetallic, maskMetallic, hasMask);
                half metallic = dot(splatControl, defaultMetallic);

                half4 maskOcclusion = half4(masks[0].g, masks[1].g, masks[2].g, masks[3].g);
                defaultOcclusion = lerp(defaultOcclusion, maskOcclusion, hasMask);
                half occlusion = dot(splatControl, defaultOcclusion);

                // --- Neige
                // Normale géométrique du terrain (sans les normal maps des layers) pour décider où la neige se dépose
                InputData geoData;
                InitializeInputData(IN, half3(0.0h, 0.0h, 1.0h), geoData);

                float3 snowDir = _SnowDirection.xyz;
                snowDir = dot(snowDir, snowDir) > 1e-5 ? normalize(snowDir) : float3(0, 1, 0);
                float facing = dot((float3)geoData.normalWS, snowDir); // 1 = surface horizontale (dessus)

                float3 posWS = IN.positionWS;
                float2 vor = Voronoi(posWS.xz * _VoronoiScale);
                float vorValue = lerp(vor.x, vor.y, _VoronoiMode);

                // Le Voronoi décale le seuil de pente : le bord de la neige devient irrégulier
                float cosMax = cos(radians(_SnowMaxSlope));
                float threshold = cosMax - (vorValue - 0.5) * _VoronoiStrength;
                float softness = max(_SnowSoftness, 1e-4);
                float snowMask = smoothstep(threshold, threshold + softness, facing);

                // Altitude minimale (optionnelle) et pente 0° = pas de neige
                snowMask *= saturate((posWS.y - _SnowMinHeight) / max(_SnowHeightFade, 0.01));
                snowMask *= step(0.001, _SnowMaxSlope);

                // Zones sans neige : plus on a peint un layer marqué "sans neige", moins il y a de neige
                half4 noSnowLayers = half4(_NoSnowLayer0, _NoSnowLayer1, _NoSnowLayer2, _NoSnowLayer3);
                snowMask *= 1.0 - saturate(dot(splatControl, noSnowLayers));

                // Textures de neige en espace monde (XZ) : pas d'étirement sur les pentes
                float2 snowUV = posWS.xz * _SnowTiling;
                half3 snowAlbedo = SAMPLE_TEXTURE2D(_SnowTex, sampler_SnowTex, snowUV).rgb * _SnowColor.rgb;
                snowAlbedo *= lerp(1.0h, 0.8h + 0.4h * (half)vor.y, _VoronoiTint);
                half3 snowNormalTS = UnpackNormalScale(SAMPLE_TEXTURE2D(_SnowNormal, sampler_SnowTex, snowUV), _SnowNormalScale);

                half m = (half)snowMask;
                albedo     = lerp(albedo, snowAlbedo, m);
                normalTS   = normalize(lerp(normalTS, snowNormalTS, m));
                metallic   = lerp(metallic, 0.0h, m);
                smoothness = lerp(smoothness, _SnowSmoothness, m);
                occlusion  = lerp(occlusion, 1.0h, m);

                // --- Éclairage (identique au Terrain Lit)
                InputData inputData;
                InitializeInputData(IN, normalTS, inputData);
                SetupTerrainDebugTextureData(inputData, IN.uvMainAndLM.xy);

            #if defined(_DBUFFER)
                half3 specular = half3(0.0h, 0.0h, 0.0h);
                ApplyDecal(IN.clipPos,
                    albedo,
                    specular,
                    inputData.normalWS,
                    metallic,
                    occlusion,
                    smoothness);
            #endif

                InitializeBakedGIData(IN, inputData);

                half4 color = UniversalFragmentPBR(inputData, albedo, metallic, /* specular */ half3(0.0h, 0.0h, 0.0h), smoothness, occlusion, /* emission */ half3(0, 0, 0), alpha);

                SplatmapFinalColor(color, inputData.fogCoord);

                outColor = half4(color.rgb, 1.0h);

            #ifdef _WRITE_RENDERING_LAYERS
                outRenderingLayers = EncodeMeshRenderingLayer();
            #endif
            }
            ENDHLSL
        }

        // ------------------------------------------------------------
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }

            ZWrite On
            ColorMask 0

            HLSLPROGRAM
            #pragma target 2.0

            #pragma vertex ShadowPassVertex
            #pragma fragment ShadowPassFragment

            #pragma multi_compile_instancing
            #pragma instancing_options assumeuniformscaling nomatrices nolightprobe nolightmap

            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW

            #include "Packages/com.unity.render-pipelines.universal/Shaders/Terrain/TerrainLitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/Terrain/TerrainLitPasses.hlsl"
            ENDHLSL
        }

        // ------------------------------------------------------------
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }

            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma target 2.0

            #pragma vertex DepthOnlyVertex
            #pragma fragment DepthOnlyFragment

            #pragma multi_compile_instancing
            #pragma instancing_options assumeuniformscaling nomatrices nolightprobe nolightmap

            #include "Packages/com.unity.render-pipelines.universal/Shaders/Terrain/TerrainLitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/Terrain/TerrainLitPasses.hlsl"
            ENDHLSL
        }

        // ------------------------------------------------------------
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            ZWrite On

            HLSLPROGRAM
            #pragma target 2.0

            #pragma vertex DepthNormalOnlyVertex
            #pragma fragment DepthNormalOnlyFragment

            #pragma shader_feature_local _NORMALMAP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"

            #pragma multi_compile_instancing
            #pragma instancing_options assumeuniformscaling nomatrices nolightprobe nolightmap

            #include "Packages/com.unity.render-pipelines.universal/Shaders/Terrain/TerrainLitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/Terrain/TerrainLitDepthNormalsPass.hlsl"
            ENDHLSL
        }

        // ------------------------------------------------------------
        Pass
        {
            Name "SceneSelectionPass"
            Tags { "LightMode" = "SceneSelectionPass" }

            HLSLPROGRAM
            #pragma target 2.0

            #pragma vertex DepthOnlyVertex
            #pragma fragment DepthOnlyFragment

            #pragma multi_compile_instancing
            #pragma instancing_options assumeuniformscaling nomatrices nolightprobe nolightmap

            #define SCENESELECTIONPASS
            #include "Packages/com.unity.render-pipelines.universal/Shaders/Terrain/TerrainLitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/Terrain/TerrainLitPasses.hlsl"
            ENDHLSL
        }

        // Utilisé uniquement pour le bake des lightmaps
        Pass
        {
            Name "Meta"
            Tags { "LightMode" = "Meta" }

            Cull Off

            HLSLPROGRAM
            #pragma vertex TerrainVertexMeta
            #pragma fragment TerrainFragmentMeta

            #pragma multi_compile_instancing
            #pragma instancing_options assumeuniformscaling nomatrices nolightprobe nolightmap
            #pragma shader_feature EDITOR_VISUALIZATION

            #define _METALLICSPECGLOSSMAP 1
            #define _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A 1

            #include "Packages/com.unity.render-pipelines.universal/Shaders/Terrain/TerrainLitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/Terrain/TerrainLitMetaPass.hlsl"
            ENDHLSL
        }

        UsePass "Hidden/Nature/Terrain/Utilities/PICKING"
    }

    // Layers 5 et plus (sans neige), carte de base lointaine (sans neige) : voir les notes d'utilisation
    Dependency "AddPassShader" = "Hidden/Universal Render Pipeline/Terrain/Lit (Add Pass)"
    Dependency "BaseMapShader" = "Hidden/Universal Render Pipeline/Terrain/Lit (Base Pass)"
    Dependency "BaseMapGenShader" = "Hidden/Universal Render Pipeline/Terrain/Lit (Basemap Gen)"
    Fallback "Hidden/Universal Render Pipeline/FallbackError"
}
