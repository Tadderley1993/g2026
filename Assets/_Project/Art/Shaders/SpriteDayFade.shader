// Sprite shader that blends one picture into another (dawn into sunrise, sunrise into
// morning). Blending inside the shader keeps see-through clouds and soft edges at the same
// strength for the whole fade; stacking two sprites would make them thicker halfway.
// Both pictures must be the same size and not packed in a sprite atlas.
Shader "Gerald/SpriteDayFade"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        [PerRendererData] _NextTex ("Next Texture", 2D) = "white" {}
        _Fade ("Fade to next", Range(0, 1)) = 0
        _Color ("Tint", Color) = (1,1,1,1)
        [HideInInspector] _RendererColor ("RendererColor", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
        [PerRendererData] _AlphaTex ("External Alpha", 2D) = "white" {}
        [PerRendererData] _EnableExternalAlpha ("Enable External Alpha", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "False"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex SpriteVert
            #pragma fragment FadeFrag
            #pragma target 2.0
            #include "UnitySprites.cginc"

            sampler2D _NextTex;
            half _Fade;

            fixed4 FadeFrag(v2f IN) : SV_Target
            {
                fixed4 c = lerp(tex2D(_MainTex, IN.texcoord), tex2D(_NextTex, IN.texcoord), _Fade) * IN.color;
                c.rgb *= c.a;
                return c;
            }
            ENDCG
        }
    }
}
