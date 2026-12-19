Shader "LegendOfCat/StudyTerrain"
{
    Properties {
        _MainTex ("Painted terrain module", 2D) = "white" {}
        [HideInInspector] _CourseOriginY ("Course origin", Float) = 0
        [HideInInspector] _CourseScale ("Course scale", Float) = 1
        _DryMask ("Dry passage coverage", 2D) = "black" {}
        _DryRect ("Coverage world rectangle", Vector) = (0,0,1,1)
        _UseDryMask ("Use passage coverage", Float) = 0
    }
    SubShader {
        Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
        Cull Off
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            sampler2D _DryMask; float4 _DryRect; float _UseDryMask;
            float _CourseOriginY, _CourseScale;
            struct Input { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct Output { float4 vertex : SV_POSITION; float2 uv : TEXCOORD0; float height : TEXCOORD1; float2 world : TEXCOORD2; };
            Output vert(Input v) {
                Output o; o.vertex = UnityObjectToClipPos(v.vertex); o.uv = v.uv; o.world=mul(unity_ObjectToWorld,v.vertex).xy;
                o.height = (mul(unity_ObjectToWorld, v.vertex).y - _CourseOriginY) / _CourseScale; return o;
            }
            fixed4 frag(Output i) : SV_Target {
                fixed4 color = tex2D(_MainTex, i.uv);
                // Reject generated haze outside the authored rock and leaf contours.
                clip(color.a - 0.95);
                // Share the river's warm sage atmosphere without losing landing contrast.
                float luminance = dot(color.rgb, float3(0.2126, 0.7152, 0.0722));
                color.rgb = lerp(luminance.xxx, color.rgb, 0.80);
                color.rgb *= float3(0.95, 0.98, 1.02);
                float foot = 1 - smoothstep(-3.4, -1.3, i.height);
                float2 dryUV=(i.world-_DryRect.xy)/_DryRect.zw;
                float dry=tex2D(_DryMask,saturate(dryUV)).g*step(0,dryUV.x)*step(dryUV.x,1)*step(0,dryUV.y)*step(dryUV.y,1)*_UseDryMask;
                // Main-route foundations do not protrude into the permanently dry cave volume.
                if(i.height< -3.35)clip(.5-dry);
                foot *= 1-dry;
                color.rgb = lerp(color.rgb, float3(0.57, 0.64, 0.57), 0.06 + foot * 0.11);
                // A restrained cool damp zone connects the submerged rocks to the teal river.
                color.rgb *= lerp(float3(1, 1, 1), float3(0.79, 0.91, 0.93),
                    (1 - smoothstep(-3.45, -2.85, i.height))*(1-dry));
                color.a = 1;
                return color;
            }
            ENDCG
        }
    }
}
