Shader "SlimeSwing/Acid2D"
{
    Properties
    {
        _DeepColor ("Deep Color", Color) = (0.02, 0.22, 0.08, 1)
        _SurfaceColor ("Surface Color", Color) = (0.12, 0.72, 0.22, 1)
        _FoamColor ("Foam Color", Color) = (0.55, 1.0, 0.35, 1)
        _OutlineColor ("Top Outline Color", Color) = (0.02, 0.06, 0.04, 1)
        _OutlineThickness ("Outline Thickness", Range(0.0, 0.08)) = 0.025
        _WaveSpeed ("Wave Speed", Float) = 2.5
        _WaveFreq ("Wave Frequency", Float) = 1.6
        _WaveAmp ("Wave Amplitude", Range(0, 0.15)) = 0.04
        _FoamThickness ("Foam Thickness", Range(0.01, 0.2)) = 0.08
        _BubbleScale ("Bubble Density", Float) = 1.4
        _BubbleSpeed ("Bubble Rise Speed", Float) = 1.2
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Back

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 worldPos : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _DeepColor;
                half4 _SurfaceColor;
                half4 _FoamColor;
                half4 _OutlineColor;
                float _OutlineThickness;
                float _WaveSpeed;
                float _WaveFreq;
                float _WaveAmp;
                float _FoamThickness;
                float _BubbleScale;
                float _BubbleSpeed;
            CBUFFER_END

            float hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            // Круглые пузыри в мировых координатах (не растягиваются)
            float Bubbles(float2 worldPos, float scale, float speed)
            {
                float2 p = worldPos * scale;
                p.y -= _Time.y * speed;

                float2 id = floor(p);
                float2 gv = frac(p) - 0.5;

                float rnd = hash21(id);
                float offsetX = sin(_Time.y * 2.0 + rnd * 6.28) * 0.2;
                float radius = lerp(0.08, 0.22, frac(rnd * 17.3));

                float d = length(gv - float2(offsetX, 0.0));
                float circle = smoothstep(radius, radius - 0.05, d);
                return circle * step(0.65, rnd);
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                float3 posWS = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionHCS = TransformWorldToHClip(posWS);
                OUT.uv = IN.uv;
                OUT.worldPos = posWS.xy;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 uv = IN.uv;

                // Волны по мировой координате X
                float wave = sin(IN.worldPos.x * _WaveFreq + _Time.y * _WaveSpeed) * _WaveAmp
                           + sin(IN.worldPos.x * _WaveFreq * 2.1 - _Time.y * _WaveSpeed * 1.4) * (_WaveAmp * 0.45);

                float surfaceY = 0.85 + wave;
                float topEdge = surfaceY + _OutlineThickness;

                // Всё выше контура — прозрачно
                float alpha = smoothstep(topEdge + 0.01, topEdge - 0.01, uv.y);
                if (alpha <= 0.01) discard;

                // Градиент глубины
                float depthGrad = saturate(uv.y / surfaceY);
                half3 col = lerp(_DeepColor.rgb, _SurfaceColor.rgb, depthGrad);

                // Два слоя круглых пузырей
                float b1 = Bubbles(IN.worldPos, _BubbleScale, _BubbleSpeed);
                float b2 = Bubbles(IN.worldPos + 1.37, _BubbleScale * 1.5, _BubbleSpeed * 0.7) * 0.6;
                col = lerp(col, _FoamColor.rgb, saturate(b1 + b2) * 0.75);

                // Яркая пена у поверхности
                float foam = smoothstep(surfaceY - _FoamThickness, surfaceY - 0.005, uv.y);
                col = lerp(col, _FoamColor.rgb * 1.25, foam);

                // Чёткий тёмный контур по самому верху волны
                float outline = smoothstep(surfaceY - 0.005, surfaceY + 0.005, uv.y);
                col = lerp(col, _OutlineColor.rgb, outline);

                return half4(col, alpha);
            }
            ENDHLSL
        }
    }
}
