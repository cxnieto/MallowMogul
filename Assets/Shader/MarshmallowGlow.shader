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
        _Gold ("Gold", Range(0,1)) = 0
        _GoldColor ("Gold Color", Color) = (1,0.78,0.25,1)
        _GoldAmount ("Gold Tint Amount", Range(0,1)) = 0.55
        _ShineSpeed ("Shine Speed", Float) = 0.35
        _ShineWidth ("Shine Width", Range(0.01,0.5)) = 0.12
        _ShineIntensity ("Shine Intensity", Range(0,2)) = 0.9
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
            float _Gold;
            fixed4 _GoldColor;
            float _GoldAmount;
            float _ShineSpeed;
            float _ShineWidth;
            float _ShineIntensity;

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

                float lum = dot(tex.rgb, float3(0.299, 0.587, 0.114));
                tex.rgb = lerp(tex.rgb, lum * _GoldColor.rgb * 1.35, _Gold * _GoldAmount);

                // center travels past uv 1.0 on purpose: the band is off-sprite ~half the cycle, giving a pause between sweeps
                float center = lerp(-0.3, 2.3, frac(_Time.y * _ShineSpeed));
                float band = saturate(1 - abs((i.uv.x + i.uv.y) * 0.5 - center) / _ShineWidth);
                tex.rgb += band * band * _ShineIntensity * _Gold * lerp(float3(1,1,1), _GoldColor.rgb, 0.4);

                fixed4 glowColor = lerp(_GlowColor, _GoldColor, _Gold);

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
                float glowA = around * (1 - tex.a) * _GlowStrength * pulse * glowColor.a;

                tex.rgb += glowColor.rgb * (_GlowStrength * pulse * 0.2);

                float outA = tex.a + glowA * (1 - tex.a);
                float3 outRgb = (tex.rgb * tex.a + glowColor.rgb * glowA * (1 - tex.a)) / max(outA, 1e-4);
                return fixed4(outRgb, outA);
            }
            ENDCG
        }
    }
}
