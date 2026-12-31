Shader "DuAnMa/ConstructionSky"
{
    Properties { _MainTex ("Backdrop", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            float4 Vert(float3 positionOS : POSITION) : SV_POSITION
            {
                return TransformObjectToHClip(positionOS);
            }

            half4 Frag(float4 position : SV_POSITION) : SV_Target
            {
                float2 uv = position.xy / _ScaledScreenParams.xy;
                #if UNITY_UV_STARTS_AT_TOP
                    if (_ProjectionParams.x > 0.0) uv.y = 1.0 - uv.y;
                #endif
                // Preserve the skyline along the top of wide mobile displays.
                float aspect = _ScaledScreenParams.x / _ScaledScreenParams.y;
                uv.x = (uv.x - 0.5) * min(1.0, aspect * 0.75) + 0.5;
                uv.y = 0.91 - (1.0 - uv.y) * min(0.91, 1.33333 / aspect);
                return SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);
            }
            ENDHLSL
        }
    }
}
