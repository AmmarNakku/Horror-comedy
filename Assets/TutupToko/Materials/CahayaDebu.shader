Shader "TutupToko/CahayaDebu"
{
    Properties
    {
        _Tint ("Warna dan kerapatan", Color) = (1,0.85,0.57,0.07)
        _Slope ("Tangen setengah sudut", Float) = 0.4
        _Range ("Jangkauan", Float) = 5
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+10" }
        Pass
        {
            Blend One One
            Cull Front
            ZWrite Off
            ZTest Always
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                float _Slope;
                float _Range;
            CBUFFER_END

            struct Varyings
            {
                float4 clip : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            Varyings Vert(float3 positionOS : POSITION)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(positionOS);
                output.clip = TransformWorldToHClip(output.positionWS);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.clip.xy / _ScaledScreenParams.xy;
                float3 origin = GetCameraPositionWS();
                float3 ray = normalize(input.positionWS-origin);
                float depth = LinearEyeDepth(SampleSceneDepth(uv),_ZBufferParams);
                float distanceToSurface = depth / max(0.001,-TransformWorldToViewDir(ray).z);
                float3 axis = TransformObjectToWorldDir(float3(0,0,1));
                float3 tip = TransformObjectToWorld(float3(0,0,-.5));
                float3 offset = origin-tip;
                float center = dot(-offset,ray);
                float start = max(0,center-_Range);
                float stepSize = max(0,min(distanceToSurface,center+_Range*1.15)-start)/16;
                float density = 0;
                // Integrate only the air in front of opaque surfaces.
                [unroll] for (int i=0;i<16;i++)
                {
                    float3 p = offset + ray*(start + (i+.5)*stepSize);
                    float z = dot(p,axis);
                    float3 radial = p-axis*z;
                    float r = max(.01,z*_Slope);
                    float core = saturate(1-dot(radial,radial)/(r*r));
                    density += core*core*saturate(z*3)*saturate(1-z/_Range);
                }
                return half4(_Tint.rgb*_Tint.a*density*stepSize,0);
            }
            ENDHLSL
        }
    }
}
