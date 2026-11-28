Shader "RooftopRunner/RunnerCutout"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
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
            fixed4 CutoutFragment(v2f input) : SV_Target
            {
                fixed4 c = SampleSpriteTexture(input.texcoord) * input.color;
                c.a = smoothstep(.86, .97, c.a);
                c.rgb *= c.a;
                return c;
            }
            ENDCG
        }
    }
}
