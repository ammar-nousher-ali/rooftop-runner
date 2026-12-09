Shader "RooftopRunner/Roof Finish"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Shadow ("Shadow", Color) = (0,0,0,1)
        _Body ("Body", Color) = (1,1,1,1)
        _Light ("Highlight", Color) = (1,1,1,1)
        _Polish ("Metal polish", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" }
        Cull Off Lighting Off ZWrite Off ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Vertex { float4 pos : POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
            struct Pixel { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
            sampler2D _MainTex;
            fixed4 _Shadow, _Body, _Light;
            half _Polish;
            Pixel vert(Vertex v)
            {
                Pixel o;
                o.pos = UnityObjectToClipPos(v.pos);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }
            fixed4 frag(Pixel i) : SV_Target
            {
                fixed4 original = tex2D(_MainTex, i.uv);
                half value = dot(original.rgb, half3(.299,.587,.114));
                half3 pigment = lerp(_Shadow.rgb, _Body.rgb, smoothstep(.02,.53,value));
                pigment = lerp(pigment, _Light.rgb, smoothstep(.45,.95,value));
                half shine = 1 - smoothstep(.012,.065,abs(frac(i.uv.x * 3 + i.uv.y * 1.2)-.5));
                pigment += _Polish * shine * smoothstep(.18,.85,value) * .20;
                return fixed4(pigment,original.a) * i.color;
            }
            ENDCG
        }
    }
}
