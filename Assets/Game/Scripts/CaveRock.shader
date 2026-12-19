Shader "LegendOfCat/CaveRock"
{
    // The cave terrain kit. One seamless stone tile fills every solid body in world space.
    // Seamless edge bands (boulders, turf, cliff faces, roof lobes) follow each exposed contour
    // by arc length and are laid over that stone as cut-outs, so a band never ends in a seam.
    // Everything gets the main route's colour grade, so the cave belongs to the same world.
    Properties {
        _Stone("Seamless stone tile",2D)="gray"{}
        _StoneSize("Stone tile size in metres",Float)=6
        _MainTex("Edge strip, painted piece or effect",2D)="white"{}
        _Strip("Band width m, height m, contour v",Vector)=(8,4.8,.5,0)
        _Ceiling("Band hangs below its contour",Float)=0
        _Falls("Fern grotto",2D)="gray"{}
        _BackWall("Hall back wall: recesses and pillars",2D)="gray"{}
        _WallStrip("Back wall strip: left, right, floor, height in metres",Vector)=(0,0,0,1)
        _StreamClock("Flow time",Float)=0
        _Shade("Recess tint",Float)=1
        _Origin("Cave origin and scale",Vector)=(0,0,1,1)
        _DryMask("Permanent river coverage",2D)="white"{}
        _DryRect("Coverage world rectangle",Vector)=(0,0,1,1)
        _UseDryMask("Use river contact",Float)=0
        _Lake("Lake: water line, left, right, wall glow",Vector)=(-26.38,95.9,104,1)
        _TopLight("Light on the band's upper edge",Float)=0
        _Opacity("Cover opacity",Float)=1
        [HideInInspector]_SrcBlend("Source blend",Float)=5
        [HideInInspector]_DstBlend("Destination blend",Float)=10
        [HideInInspector]_ZWrite("Depth write",Float)=1
    }
    SubShader {
        Tags {"Queue"="Geometry" "RenderType"="Opaque"}
        ZWrite [_ZWrite] Cull Off
        Blend [_SrcBlend] [_DstBlend]
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local_fragment _ CAVE_SHELF CAVE_RIM CAVE_SOFT CAVE_WALL CAVE_WATER CAVE_GLOW CAVE_SHAFT CAVE_COVER
            #include "UnityCG.cginc"
            sampler2D _Stone,_MainTex,_Falls,_DryMask,_BackWall;
            float4 _Strip,_Origin,_DryRect,_Lake,_WallStrip;
            float _StoneSize,_Ceiling,_StreamClock,_Shade,_UseDryMask,_TopLight,_Opacity;
            // A band's uv is (arc length, distance into the rock) in metres. Its ends: x is the
            // distance to the nearest tapered end, y and z the band's reach outside and inside.
            // Effects use the ends as (phase, strength, unused).
            struct Input{float4 vertex:POSITION;float2 uv:TEXCOORD0;float4 ends:TEXCOORD1;};
            struct Output{float4 vertex:SV_POSITION;float2 uv:TEXCOORD0;float2 world:TEXCOORD1;float4 ends:TEXCOORD2;};
            Output vert(Input v){Output o;o.vertex=UnityObjectToClipPos(v.vertex);o.uv=v.uv;o.ends=v.ends;o.world=(mul(unity_ObjectToWorld,v.vertex).xy-_Origin.xy)/_Origin.z;return o;}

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
            // Daylight reaches the approach, the entrance slope and the outer bank; the halls are shaded.
            float Daylight(float2 world) {
                float mouths=max(1-smoothstep(4,13,world.x),smoothstep(199,209,world.x));
                return saturate(mouths+smoothstep(-5,-1,world.y));
            }
            // The main route's grade (StudyTerrain): 20 percent desaturation, a cool-neutral tint and
            // a faint sage veil. Inside, the same grade only darkens, without a blue cast.
            float3 Grade(float3 c,float2 world) {
                float luma=dot(c,float3(.2126,.7152,.0722));
                c=lerp(luma.xxx,c,.8)*float3(.95,.98,1.02);
                c=lerp(c,float3(.57,.64,.57),.06);
                return c*lerp(float3(.7,.7,.72),1,Daylight(world));
            }
            // Wet rock gleams darker just above the lake, with a little light thrown up from it.
            float3 Wet(float3 c,float2 world) {
                float shore=step(_Lake.y-1.2,world.x)*step(world.x,_Lake.z+.8);
                float above=world.y-_Lake.x;
                float wet=shore*(1-smoothstep(0,.55,above))*step(-.6,above);
                return c*lerp(1,.72,wet);
            }

            fixed4 chamber(float2 world) {
                fixed3 rock=Stone(world,_StoneSize*1.6);
                float stream=0;
                if (world.x>79 && world.x<113) {
                    // The painted pool sits below the lake, so no water appears where Mika can fall through.
                    float2 uv=(world-float2(80,-29.6))/float2(32,16);
                    float seam=sin(world.y*.73)*.028;
                    stream=(1-smoothstep(.011,.034,abs(uv.x-.508)))*smoothstep(.13,.18,uv.y)*(1-smoothstep(.89,.94,uv.y));
                    // The fall's own painted streaks slide down: two copies offset half a cycle apart,
                    // each faded out while it jumps back, so the flow loops without bands or a flash.
                    float cycle=_StreamClock*.45;
                    float first=frac(cycle),second=frac(cycle+.5);
                    float blend=abs(first*2-1);
                    float2 drop=float2(0,.05)*stream;
                    float3 flowing=lerp(tex2D(_Falls,saturate(uv+drop*first)).rgb,tex2D(_Falls,saturate(uv+drop*second)).rgb,blend);
                    float3 falls=lerp(tex2D(_Falls,saturate(uv)).rgb,flowing,stream)*(1.3+stream*.2);
                    float grotto=smoothstep(0,.2,uv.x+seam)*(1-smoothstep(.8,1,uv.x+seam));
                    grotto*=smoothstep(-.045,.12,uv.y)*(1-smoothstep(.88,1.05,uv.y));
                    rock=lerp(rock,falls,grotto);
                    stream*=grotto;
                }
                // In a hall, a painted back wall of recesses and pillars gives the chamber depth. It
                // wraps along the hall and fades into the plain wall at both ends and towards the roof.
                if (world.x>_WallStrip.x && world.x<_WallStrip.y) {
                    float2 uv=float2((world.x-_WallStrip.x)/(_WallStrip.w*1.5),(world.y-_WallStrip.z)/_WallStrip.w);
                    // Every other repeat is mirrored, so the recesses do not line up like copies.
                    uv.x=1-abs(frac(uv.x*.5)*2-1);
                    float3 hall=tex2D(_BackWall,uv).rgb;
                    float blend=smoothstep(_WallStrip.x,_WallStrip.x+4,world.x)*(1-smoothstep(_WallStrip.y-4,_WallStrip.y,world.x));
                    blend*=1-smoothstep(.82,1,uv.y);
                    rock=lerp(rock,hall,blend);
                }
                // Keep the backdrop quieter than the playable stone, so it never reads as a ledge.
                float luma=dot(rock,float3(.299,.587,.114));
                rock=lerp(rock,lerp(luma.xxx,rock,.62)*.9,1-stream);
                // Light from the lake ripples over the wall behind it.
                float lake=smoothstep(_Lake.y-1,_Lake.y+1.5,world.x)*(1-smoothstep(_Lake.z-1.5,_Lake.z+1,world.x));
                float height=world.y-_Lake.x;
                lake*=smoothstep(-.1,.25,height)*(1-smoothstep(.6,2.4,height));
                // A fine web of light: two warped ripple fields multiplied, so only their crossings glow.
                float2 p=world*float2(3.4,4.1);
                float t=_StreamClock*.8;
                float a=sin(p.x+1.7*sin(p.y*.8+t)+t*.6),b=sin(p.y*1.2-1.5*sin(p.x*.7-t*.9)-t*.5);
                float caustic=pow(saturate(1-abs(a)),3)*pow(saturate(1-abs(b)),3)*2;
                rock+=float3(.06,.11,.10)*caustic*lake*_Lake.w;
                // Daylight from the mouth warms the last few metres of wall. The wall itself
                // stays solid; the opening is cut by its outline, not faded.
                float spill=smoothstep(194,205,world.x);
                rock=lerp(rock,rock*float3(1.45,1.3,1.05)+float3(.05,.04,.01),spill*.8);
                rock+=float3(.34,.23,.10)*spill*spill*(1-smoothstep(-6,-2,world.y)*.5);
                return fixed4(rock,1);
            }

            fixed4 frag(Output i):SV_Target{
                fixed4 c;
            #if defined(CAVE_GLOW)
                // Light drawn on top (spray, mist, ripples, dust): premultiplied, so alpha 0 adds it.
                fixed4 glow=tex2D(_MainTex,i.uv);
                // A slow, gentle swell per sprite. (The phase carries the sprite's position, so it
                // must not scale the rate: that made the foam pulse about ten times a second.)
                float flicker=.88+.12*sin(_StreamClock*(.8+frac(i.ends.x*.37)*.5)+i.ends.x*6.28);
                return fixed4(glow.rgb*_Shade*i.ends.y*flicker,0);
            #elif defined(CAVE_SHAFT)
                // A soft beam through a crack in the roof: u across the beam, v down it. Dust sparkles drift through it.
                float across=1-abs(i.uv.x*2-1);
                float beam=across*across*smoothstep(0,.12,i.uv.y)*(1-smoothstep(.55,1,i.uv.y));
                float sway=.85+.15*sin(_StreamClock*.6+i.ends.x);
                float2 cell=float2(i.uv.x*9,i.uv.y*14+_StreamClock*.18);
                float2 id=floor(cell);
                float seed=frac(sin(dot(id,float2(12.9898,78.233))+i.ends.x)*43758.5453);
                float2 spot=frac(cell)-float2(frac(seed*7.1),frac(seed*3.7));
                float mote=smoothstep(.09,0,length(spot*float2(1,.7)))*step(.55,seed)*(.6+.4*sin(_StreamClock*2+seed*20));
                float3 light=float3(1,.86,.6)*(beam*.16*sway+mote*beam*.9);
                return fixed4(light*_Shade*i.ends.y,0);
            #elif defined(CAVE_WATER)
                // The lake: the main river's painting below its surface row, translucent, calmer and
                // darker for the cave, with a thin bright water line and the fall mirrored under it.
                float t=_StreamClock;
                float wave=.010*sin(i.world.x*2.3-t*1.1)+.006*sin(i.world.x*5.1+t*1.7);
                float below=_Lake.x+wave-i.world.y;
                clip(below);
                float2 uv=float2((i.world.x-_Lake.y)/16+.02*sin(t*.07),.262-below/10.67);
                uv.x+=.0025*sin(i.world.y*30+t*1.3)*(1-smoothstep(.05,.3,below));
                float3 water=tex2D(_MainTex,uv).rgb;
                float luma=dot(water,float3(.2126,.7152,.0722));
                // Sun glints become soft teal light; the water darkens with depth.
                water=lerp(water,float3(.18,.46,.45)*(.6+luma),.45);
                water*=lerp(.72,.34,smoothstep(0,.5,below));
                float edge=1-smoothstep(0,.03,below);
                float fall=exp(-abs(i.world.x-96.3)*2)*(1-smoothstep(0,.3,below))*(.75+.25*sin(i.world.y*80+t*5));
                water+=float3(.5,.6,.56)*edge*.6+float3(.3,.4,.4)*fall*.3;
                float alpha=max(lerp(.48,.86,smoothstep(0,.45,below)),edge*.9);
                alpha*=smoothstep(_Lake.y,_Lake.y+.3,i.world.x)*(1-smoothstep(_Lake.z-.02,_Lake.z+.08,i.world.x));
                water=Grade(water,i.world)*_Shade;
                return fixed4(water*alpha,alpha);
            #elif defined(CAVE_SHELF)
                // Painted pieces: shelves, plants, corner pieces and hall dressing.
                c=tex2D(_MainTex,i.uv);
                clip(c.a-.55);
                c.a=1;
            #elif defined(CAVE_RIM)
                float inward=i.uv.y;
                c=Band(i.uv.x,inward);
                if(i.ends.w>.5){
                    // A rocky free end: the grass rounds over in its last third of a metre, and the
                    // stones below break off along an almost upright edge that follows the dark gaps.
                    float top=saturate(1-i.ends.x/.35);
                    clip(inward+i.ends.y-i.ends.y*(1-sqrt(1-top*top)));
                    // Judged on a blurred sample (a coarse mip), so the edge follows whole stones, not grains.
                    float v=_Ceiling>.5 ? _Strip.z+inward/_Strip.y : _Strip.z-inward/_Strip.y;
                    float gaps=dot(tex2Dbias(_MainTex,float4(i.uv.x/_Strip.x,v,0,3.5)).rgb,float3(.299,.587,.114));
                    clip(i.ends.x-(.1+saturate(inward)*.18+(gaps-.3)*.45));
                }else{
                    // Free ends taper to a rounded point over their last metre instead of a straight cut.
                    float cap=saturate(1-i.ends.x/.9);
                    float pinch=(i.ends.y+i.ends.z)*.5*(1-sqrt(1-cap*cap));
                    clip(min(inward+i.ends.y-pinch,i.ends.z-pinch-inward));
                }
                clip(c.a-.5);
                c.a=1;
                // Light from above catches the boulder tops, so the walkable edge reads clearly.
                c.rgb*=1+_TopLight*(1-smoothstep(-.1,.6,inward));
            #elif defined(CAVE_SOFT)
                // A soft band: its own alpha, faded in over a metre from its free ends, blended over the stone.
                c=Band(i.uv.x,i.uv.y);
                c.a*=saturate(i.ends.x);
            #elif defined(CAVE_WALL)
                c=chamber(i.world);
            #elif defined(CAVE_COVER)
                // Rock above the cave roof, shown only while Mika is inside: the same stone as the roof.
                c=fixed4(Stone(i.world,_StoneSize),1);
            #else
                c=fixed4(Stone(i.world,_StoneSize),1);
            #endif
            #if !defined(CAVE_GLOW) && !defined(CAVE_SHAFT) && !defined(CAVE_WATER)
                // Shared lighting, so a band and the stone behind it always match where they meet.
                float2 lit=i.world;
            #if defined(CAVE_COVER)
                // Lit like the top of the roof below it, so the roof simply looks thicker.
                lit.y=min(lit.y,-4.5);
            #endif
                c.rgb=Wet(Grade(c.rgb,lit),i.world)*_Shade;
                float2 world=i.world*_Origin.z+_Origin.xy;
                if (_UseDryMask>.5 && world.y> -5.4 && world.y< -2.85) {
                    float2 maskUV=(world-_DryRect.xy)/_DryRect.zw;
                    float wet=1-tex2D(_DryMask,saturate(maskUV)).r;
                    wet*=smoothstep(-5.4,-4.9,world.y)*(1-smoothstep(-3.15,-2.85,world.y));
                    c.rgb*=lerp(float3(1,1,1),float3(.68,.74,.82),wet);
                }
            #if defined(CAVE_COVER)
                c.a=_Opacity*(1-smoothstep(-1.5,1,i.world.y));
            #endif
                return c;
            #endif
            }
            ENDCG
        }
    }
}
