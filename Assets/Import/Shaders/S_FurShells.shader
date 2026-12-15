Shader "Custom/FurShells"
{
    Properties
    {
        [Header(Colors)]
        _BaseColor ("Couleur centre (sombre)", Color) = (0.12, 0.12, 0.13, 1)
        _TipColor  ("Couleur pointe / bord (clair)", Color) = (0.92, 0.92, 0.9, 1)
        _RimPower  ("Puissance du bord clair", Range(0.5, 6)) = 2.0
        _RimAmount ("Intensite du bord clair", Range(0, 1)) = 0.85
        _AOStrength ("Ombre a la base des poils", Range(0, 1)) = 0.6

        [Header(Fur)]
        _Density   ("Densite des poils", Range(10, 600)) = 180
        _Length    ("Longueur", Range(0, 0.3)) = 0.06
        _Thickness ("Epaisseur", Range(0.1, 2)) = 0.9
        _MinStrand ("Longueur mini des poils (0-1)", Range(0, 1)) = 0.25
        _Curvature ("Courbure (pointe qui plie)", Range(0.5, 4)) = 1.5
        _Displacement ("Direction (gravite/vent, monde)", Vector) = (0, -0.03, 0, 0)

        [Header(Speckle)]
        _Speckle ("Grain pointille (effet crayon)", Range(0, 1)) = 0.35
    }

    SubShader
    {
        Tags { "RenderType"="TransparentCutout" "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" }

        Pass
        {
            Name "FurShell"
            Tags { "LightMode"="UniversalForward" }
            Cull Back
            ZWrite On

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _TipColor;
                float _RimPower, _RimAmount, _AOStrength;
                float _Density, _Length, _Thickness, _MinStrand, _Curvature;
                float4 _Displacement;
                float _Speckle;
                float _ShellCount;
            CBUFFER_END

            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(float, _ShellIndex)
            UNITY_INSTANCING_BUFFER_END(Props)

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                float3 positionWS : TEXCOORD2;
                float  h          : TEXCOORD3;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            float Hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_TRANSFER_INSTANCE_ID(IN, OUT);

                float idx = UNITY_ACCESS_INSTANCED_PROP(Props, _ShellIndex);
                float h = idx / max(_ShellCount - 1.0, 1.0);

                float3 posWS = TransformObjectToWorld(IN.positionOS.xyz);
                float3 nWS = TransformObjectToWorldNormal(IN.normalOS);

                posWS += nWS * _Length * h;
                posWS += _Displacement.xyz * pow(h, _Curvature);

                OUT.positionWS = posWS;
                OUT.normalWS = nWS;
                OUT.positionCS = TransformWorldToHClip(posWS);
                OUT.uv = IN.uv;
                OUT.h = h;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(IN);

                float h = IN.h;

                float2 uv = IN.uv * _Density;
                float2 id = floor(uv);
                float2 local = frac(uv) * 2.0 - 1.0;
                float rnd = lerp(_MinStrand, 1.0, Hash21(id));

                float dist = length(local);
                if (h > 0.0)
                    clip(_Thickness * (rnd - h) - dist);

                float3 N = normalize(IN.normalWS);
                float3 V = normalize(GetWorldSpaceViewDir(IN.positionWS));
                float NdotV = saturate(dot(N, V));

                float rim = pow(1.0 - NdotV, _RimPower) * _RimAmount;
                float3 col = lerp(_BaseColor.rgb, _TipColor.rgb, saturate(rim + h * 0.25));

                col *= lerp(1.0 - _AOStrength, 1.0, h);

                float grain = Hash21(IN.uv * _Density * 3.7 + h * 10.0);
                col *= 1.0 - _Speckle * step(0.65, grain) * (1.0 - rim);

                Light mainLight = GetMainLight();
                float ndl = saturate(dot(N, mainLight.direction) * 0.5 + 0.5);
                float3 ambient = SampleSH(N);
                col *= ndl * mainLight.color + ambient * 0.6;

                return half4(col, 1);
            }
            ENDHLSL
        }
    }
}
