Shader "LegendOfCat/CaveRock"
{
    // The cave terrain kit. One seamless stone tile fills every solid body in world space,
    // and seamless edge strips follow each exposed contour by arc length, so terrain can be
    // reshaped without new artwork. Strips fade into the same world-space stone below them,
    // so no strip ever ends in a visible line.
    Properties {
        _Stone("Seamless stone tile",2D)="gray"{}
        _StoneSize("Stone tile size in metres",Float)=6
        _MainTex("Edge strip or painted shelf",2D)="white"{}
        _Strip("Strip width m, height m, contour v, outside m",Vector)=(8,4.8,.88,.6)
        _Fade("Strip fade into stone, start and end m",Vector)=(1.3,2.6,0,0)
        _Ceiling("Strip hangs below its contour",Float)=0
        _Ledge("Sheltered boulder strip",2D)="white"{}
        _LedgeStrip("Sheltered strip width m, height m, contour v",Vector)=(8,4.8,.88,0)
        _BankEnds("Bank face limits along the strip",Vector)=(0,0,0,0)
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
            #pragma multi_compile_local_fragment _ CAVE_SHELF CAVE_BANK CAVE_RIM CAVE_WALL
            #include "UnityCG.cginc"
            sampler2D _Stone,_MainTex,_Ledge,_Falls,_DryMask;
            float4 _Strip,_Fade,_LedgeStrip,_BankEnds,_Origin,_DryRect;
            float _StoneSize,_Ceiling,_StreamClock,_Shade,_UseDryMask;
            struct Input{float4 vertex:POSITION;float2 uv:TEXCOORD0;float2 limits:TEXCOORD1;};
            struct Output{float4 vertex:SV_POSITION;float2 uv:TEXCOORD0;float2 world:TEXCOORD1;float limit:TEXCOORD2;};
            Output vert(Input v){Output o;o.vertex=UnityObjectToClipPos(v.vertex);o.uv=v.uv;o.limit=v.limits.x;o.world=(mul(unity_ObjectToWorld,v.vertex).xy-_Origin.xy)/_Origin.z;return o;}

            // A broad, slow tint keeps neighbouring tiles from reading as copies.
            float3 Stone(float2 world,float size) {
                float3 rock=tex2D(_Stone,world/size).rgb;
                float drift=tex2D(_Stone,world/(size*7.3)+.31).g;
                return rock*lerp(.9,1.08,smoothstep(.25,.65,drift));
            }
            // Strips are sampled at a constant scale along their contour: along is arc length
            // and inward the distance from the contour into the rock, both in metres.
            fixed4 Strip(sampler2D strip,float4 size,float along,float inward,bool hanging) {
                float v=hanging ? size.z+inward/size.y : size.z-inward/size.y;
                return tex2D(strip,float2(along/size.x,saturate(v)));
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
                return fixed4(shelf.rgb*lerp(float3(.67,.77,.81),1,daylight),1);
            #elif defined(CAVE_RIM) || defined(CAVE_BANK)
                float inward=i.uv.y;
                bool hanging=_Ceiling>.5;
                fixed4 edge=Strip(_MainTex,_Strip,i.uv.x,inward,hanging);
            #if defined(CAVE_BANK)
                // Daylight turf gives way to bare boulders where the bank runs into the cave.
                float sheltered=1-smoothstep(-10,-1.8,i.world.y-inward);
                if(sheltered>0)edge=lerp(edge,Strip(_Ledge,_LedgeStrip,i.uv.x,inward,false),sheltered);
                // Bank ends round down over their last metre instead of stopping at a straight cut.
                float left=i.uv.x-_BankEnds.x,right=_BankEnds.y-i.uv.x;
                float endDist=_BankEnds.z>0 ? right : min(left,right);
                float cap=saturate(1-endDist/.9);
                clip(inward+_Strip.w-1.25*(1-sqrt(1-cap*cap)));
                // A buried start (z>0) grows out of the rock over z metres.
                if(_BankEnds.z>0)edge.a*=smoothstep(0,_BankEnds.z,left);
            #endif
                clip(edge.a-.5);
                // The strip's lower rows are plain stone; they hand over to the shared world tile.
                float fadeEnd=min(_Fade.y,i.limit*.96);
                float fade=1-smoothstep(min(_Fade.x,fadeEnd*.5),fadeEnd,inward);
                c=fixed4(edge.rgb,fade);
                clip(c.a-.01);
            #elif defined(CAVE_WALL)
                c=chamber(i.world);
            #else
                c=fixed4(Stone(i.world,_StoneSize),1);
            #endif
                // Shared lighting, so a strip and the stone behind it always match where they meet.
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
