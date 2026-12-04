Shader "LegendOfCat/CaveRock"
{
    // The cave terrain kit. One seamless stone tile fills every solid body in world space.
    // Seamless edge bands (boulders, turf, roof lobes) follow each exposed contour by arc
    // length and are laid over that stone as cut-outs, so a band never ends in a seam.
    Properties {
        _Stone("Seamless stone tile",2D)="gray"{}
        _StoneSize("Stone tile size in metres",Float)=6
        _MainTex("Edge strip or painted shelf",2D)="white"{}
        _Strip("Band width m, height m, contour v",Vector)=(8,4.8,.5,0)
        _Ceiling("Band hangs below its contour",Float)=0
        _Falls("Fern grotto",2D)="gray"{}
        _StreamClock("Flow time",Float)=0
        _Shade("Recess tint",Float)=1
        _Origin("Cave origin and scale",Vector)=(0,0,1,1)
        _DryMask("Permanent river coverage",2D)="white"{}
        _DryRect("Coverage world rectangle",Vector)=(0,0,1,1)
        _UseDryMask("Use river contact",Float)=0
    }
    SubShader {
        Tags {"Queue"="Geometry" "RenderType"="Opaque"}
        ZWrite On Cull Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local_fragment _ CAVE_SHELF CAVE_RIM CAVE_WALL
            #include "UnityCG.cginc"
            sampler2D _Stone,_MainTex,_Falls,_DryMask;
            float4 _Strip,_Origin,_DryRect;
            float _StoneSize,_Ceiling,_StreamClock,_Shade,_UseDryMask;
            // A band's uv is (arc length, distance into the rock) in metres. Its ends: x is the
            // distance to the nearest tapered end, y and z the band's reach outside and inside.
            struct Input{float4 vertex:POSITION;float2 uv:TEXCOORD0;float4 ends:TEXCOORD1;};
            struct Output{float4 vertex:SV_POSITION;float2 uv:TEXCOORD0;float2 world:TEXCOORD1;float3 ends:TEXCOORD2;};
            Output vert(Input v){Output o;o.vertex=UnityObjectToClipPos(v.vertex);o.uv=v.uv;o.ends=v.ends.xyz;o.world=(mul(unity_ObjectToWorld,v.vertex).xy-_Origin.xy)/_Origin.z;return o;}

            // A broad, slow tint keeps neighbouring tiles from reading as copies.
            float3 Stone(float2 world,float size) {
                float3 rock=tex2D(_Stone,world/size).rgb;
                float drift=tex2D(_Stone,world/(size*7.3)+.31).g;
                return rock*lerp(.9,1.08,smoothstep(.25,.65,drift));
            }
            // Bands are sampled at a constant scale along their contour, never stretched.
            fixed4 Band(float along,float inward) {
                float v=_Ceiling>.5 ? _Strip.z+inward/_Strip.y : _Strip.z-inward/_Strip.y;
                return tex2D(_MainTex,float2(along/_Strip.x,v));
            }

            fixed4 chamber(float2 world) {
                fixed3 rock=Stone(world,_StoneSize*1.6);
                float stream=0;
                if (world.x>79 && world.x<113) {
                    // The painted pool sits below the catch floor, so no water appears where Mika can fall through.
                    float2 uv=(world-float2(80,-29.6))/float2(32,16);
                    float seam=sin(world.y*.73)*.028;
                    stream=(1-smoothstep(.011,.034,abs(uv.x-.508)))*smoothstep(.13,.18,uv.y)*(1-smoothstep(.89,.94,uv.y));
                    float ripples=sin(uv.y*170+_StreamClock*10);
                    uv.y+=stream*ripples*.006;
                    float3 falls=tex2D(_Falls,saturate(uv)).rgb*(1.3+stream*(.22+ripples*.16));
                    float grotto=smoothstep(0,.2,uv.x+seam)*(1-smoothstep(.8,1,uv.x+seam));
                    grotto*=smoothstep(-.045,.12,uv.y)*(1-smoothstep(.88,1.05,uv.y));
                    rock=lerp(rock,falls,grotto);
                    stream*=grotto;
                }
                // Keep the backdrop quieter than the playable stone, so it never reads as a ledge.
                float luma=dot(rock,float3(.299,.587,.114));
                rock=lerp(rock,lerp(luma.xxx,rock,.62)*.9,1-stream);
                // Daylight from the mouth warms the last few metres of wall. The wall itself
                // stays solid; the opening is cut by its outline, not faded.
                float spill=smoothstep(194,205,world.x);
                rock=lerp(rock,rock*float3(1.45,1.3,1.05)+float3(.05,.04,.01),spill*.8);
                rock+=float3(.34,.23,.10)*spill*spill*(1-smoothstep(-6,-2,world.y)*.5);
                return fixed4(rock,1);
            }

            fixed4 frag(Output i):SV_Target{
                fixed4 c;
            #if defined(CAVE_SHELF)
                fixed4 shelf=tex2D(_MainTex,i.uv);
                clip(shelf.a-.55);
                float daylight=smoothstep(-9,1,i.world.y);
                return fixed4(shelf.rgb*lerp(float3(.67,.77,.81),1,daylight)*_Shade,1);
            #elif defined(CAVE_RIM)
                float inward=i.uv.y;
                // Free ends taper to a rounded point over their last metre instead of a straight cut.
                float cap=saturate(1-i.ends.x/.9);
                float pinch=(i.ends.y+i.ends.z)*.5*(1-sqrt(1-cap*cap));
                clip(min(inward+i.ends.y-pinch,i.ends.z-pinch-inward));
                c=Band(i.uv.x,inward);
                clip(c.a-.5);
                c.a=1;
            #elif defined(CAVE_WALL)
                c=chamber(i.world);
            #else
                c=fixed4(Stone(i.world,_StoneSize),1);
            #endif
                // Shared lighting, so a band and the stone behind it always match where they meet.
                float shade=1-smoothstep(-10,-1,i.world.y);
                c.rgb*=lerp(float3(1.04,1,.94),float3(.77,.81,.93),shade)*_Shade;
                float2 world=i.world*_Origin.z+_Origin.xy;
                if (_UseDryMask>.5 && world.y> -5.4 && world.y< -2.85) {
                    float2 maskUV=(world-_DryRect.xy)/_DryRect.zw;
                    float wet=1-tex2D(_DryMask,saturate(maskUV)).r;
                    wet*=smoothstep(-5.4,-4.9,world.y)*(1-smoothstep(-3.15,-2.85,world.y));
                    c.rgb*=lerp(float3(1,1,1),float3(.68,.74,.82),wet);
                }
                return c;
            }
            ENDCG
        }
    }
}
