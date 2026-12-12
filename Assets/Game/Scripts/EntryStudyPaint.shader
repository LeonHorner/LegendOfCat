Shader "LegendOfCat/EntryStudyPaint"
{
    // Free-standing cave paintings (the root buttress, the fountain ruin and the spillway)
    // drawn in front of the cave terrain kit.
    Properties {
        _MainTex ("Native painting", 2D) = "white" {}
        _Recessed ("Recessed wall", Float) = 0
        _RightFeather ("Feathered right end in source UV", Float) = 0
        _CaveOrigin ("Cave frame origin", Vector) = (0,0,0,0)
        _CaveScale ("Cave frame scale", Float) = 1
    }
    SubShader {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite On Cull Off
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex; float _Recessed,_RightFeather;
            float4 _CaveOrigin;float _CaveScale;
            struct Input { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct Output { float4 vertex : SV_POSITION; float2 uv : TEXCOORD0; float2 world : TEXCOORD1; };
            Output vert(Input v) {
                Output o; o.vertex=UnityObjectToClipPos(v.vertex);o.uv=v.uv;
                o.world=(mul(unity_ObjectToWorld,v.vertex).xy-_CaveOrigin.xy)/_CaveScale;return o;
            }
            fixed4 frag(Output i) : SV_Target {
                fixed4 c=tex2D(_MainTex,i.uv);
                clip(c.a-.95);c.a=1;
                // The same recess tint as the cave terrain kit.
                float shade=1-smoothstep(-10,-1,i.world.y);
                c.rgb*=lerp(float3(1,1,1),float3(.77,.81,.93),shade);
                if(_Recessed>.5)c.rgb*=float3(.64,.68,.80);
                if(_RightFeather>0)c.a*=1-smoothstep(_RightFeather-.14,_RightFeather,i.uv.x);
                return c;
            }
            ENDCG
        }
    }
}
