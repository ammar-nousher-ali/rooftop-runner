Shader "RooftopRunner/RunnerCutout"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _ScarfUvRect ("Scarf UV Rect", Vector) = (0,0,1,1)
        _ScarfRegion ("Scarf Region (uAnchor,uSpan,vBase,vSlope)", Vector) = (0.54,0.46,0.50,0.14)
        _WindParams ("Wind (time,lift,amp,enabled)", Vector) = (0,0,0,0)
        _SoftAlpha ("Soft Alpha Mode", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off Lighting Off ZWrite Off
        Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex SpriteVert
            #pragma fragment CutoutFragment
            #include "UnitySprites.cginc"

            float4 _ScarfUvRect;
            float4 _ScarfRegion;
            float4 _WindParams;
            float _SoftAlpha;

            fixed4 CutoutFragment(v2f input) : SV_Target
            {
                float2 uv = input.texcoord;
                if (_WindParams.w > 0.5)
                {
                    float2 rectSize = max(_ScarfUvRect.zw, float2(0.0001, 0.0001));
                    float2 localUv = (uv - _ScarfUvRect.xy) / rectSize;
                    float tail = saturate((_ScarfRegion.x - localUv.x) / max(_ScarfRegion.y, 0.001));
                    float vLow = _ScarfRegion.z + _ScarfRegion.w * smoothstep(0.32, _ScarfRegion.x, localUv.x);
                    float band = smoothstep(vLow, vLow + 0.05, localUv.y);
                    float weight = tail * tail * band;
                    if (weight > 0.0001)
                    {
                        // Traveling wave propagating right-to-left (from neck toward trailing tips).
                        float wave = sin(localUv.x * 15.0 + _WindParams.x * 9.5)
                                   + 0.35 * sin(localUv.x * 27.0 + _WindParams.x * 15.0 + 1.3);
                        float disp = (wave * _WindParams.z + _WindParams.y * tail) * weight;
                        float shiftedV = clamp(localUv.y + disp, 0.002, 0.998);
                        uv.y = _ScarfUvRect.y + shiftedV * rectSize.y;
                    }
                }
                fixed4 c = SampleSpriteTexture(uv) * input.color;
                c.a = lerp(smoothstep(.86, .97, c.a), c.a, saturate(_SoftAlpha));
                c.rgb *= c.a;
                return c;
            }
            ENDCG
        }
    }
}
