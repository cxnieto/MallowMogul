Shader "MalvaClicker/MarshmallowGlow"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _GlowColor ("Glow Color", Color) = (1,0.55,0.75,1)
        _GlowStrength ("Glow Strength", Range(0,1)) = 0.2
        _GlowSize ("Glow Size (texels)", Range(1,32)) = 12
        _PulseSpeed ("Pulse Speed", Float) = 3
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            fixed4 _Color;
            fixed4 _GlowColor;
            float _GlowStrength;
            float _GlowSize;
            float _PulseSpeed;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 tex = tex2D(_MainTex, i.uv) * i.color;

                float2 d = _MainTex_TexelSize.xy * _GlowSize;
                float around = 0;
                around = max(around, tex2D(_MainTex, i.uv + float2( d.x, 0)).a);
                around = max(around, tex2D(_MainTex, i.uv + float2(-d.x, 0)).a);
                around = max(around, tex2D(_MainTex, i.uv + float2(0,  d.y)).a);
                around = max(around, tex2D(_MainTex, i.uv + float2(0, -d.y)).a);
                around = max(around, tex2D(_MainTex, i.uv + d * 0.7071).a);
                around = max(around, tex2D(_MainTex, i.uv - d * 0.7071).a);
                around = max(around, tex2D(_MainTex, i.uv + float2(d.x, -d.y) * 0.7071).a);
                around = max(around, tex2D(_MainTex, i.uv + float2(-d.x, d.y) * 0.7071).a);

                float pulse = 0.6 + 0.4 * sin(_Time.y * _PulseSpeed);
                float glowA = around * (1 - tex.a) * _GlowStrength * pulse * _GlowColor.a;

                tex.rgb += _GlowColor.rgb * (_GlowStrength * pulse * 0.2);

                float outA = tex.a + glowA * (1 - tex.a);
                float3 outRgb = (tex.rgb * tex.a + _GlowColor.rgb * glowA * (1 - tex.a)) / max(outA, 1e-4);
                return fixed4(outRgb, outA);
            }
            ENDCG
        }
    }
}
