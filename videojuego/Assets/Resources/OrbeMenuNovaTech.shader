Shader "UI/NovaTech/Orbe Menu"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "CanUseSpriteAtlas"="True" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"

            struct Entrada { float4 posicion : POSITION; float2 uv : TEXCOORD0; fixed4 tinte : COLOR; };
            struct Salida { float4 posicion : SV_POSITION; float2 uv : TEXCOORD0; fixed4 tinte : COLOR; };
            sampler2D _MainTex;

            Salida Vert(Entrada v)
            {
                Salida o;
                o.posicion = UnityObjectToClipPos(v.posicion);
                o.uv = v.uv;
                o.tinte = v.tinte;
                return o;
            }

            fixed4 Frag(Salida i) : SV_Target
            {
                fixed4 sprite = tex2D(_MainTex, i.uv);
                half luz = dot(sprite.rgb, half3(.299, .587, .114));
                half reflejo = smoothstep(.48, 1, luz) * .45;
                fixed3 orbe = lerp(i.tinte.rgb * (.12 + luz * .75), fixed3(.93, .96, 1) * i.tinte.rgb, reflejo);
                return fixed4(orbe, sprite.a * i.tinte.a);
            }
            ENDCG
        }
    }
}
