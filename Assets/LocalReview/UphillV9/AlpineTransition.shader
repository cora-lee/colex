Shader "Colex/AlpineTransitionV9" {
Properties { _Snow("Snow",Color)=(.48,.62,.69,1) _Earth("Earth",Color)=(.32,.23,.16,1) _Ice("Ice",Color)=(.25,.49,.65,1) }
SubShader {Tags {"RenderType"="Opaque"} LOD 200
CGPROGRAM
#pragma surface surf Standard fullforwardshadows
#pragma target 3.0
struct Input {float3 worldPos;};fixed4 _Snow,_Earth,_Ice;float _AlpineWarmProgress;float4 _AlpineGlintColor;
float hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
float n(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
void surf(Input IN,inout SurfaceOutputStandard o){
 float z=IN.worldPos.z;float t=z-154;float x=IN.worldPos.x-(.05*t+11*sin(t*.046));float2 p=float2(x,z);
 float broad=n(p*.37),small=n(p*1.8);float warp=(n(float2(x*.36,z*.095))-.5)*9+1.1*sin(x*1.4);
 float mz=z+warp;
 float mr=smoothstep(104,120,mz)*(1-smoothstep(140,158,mz));
 float width=7.8+1.2*sin(z*.065)+.7*sin(z*.19)+(x<0?1.4*sin(z*.13+1):1.5*sin(z*.09-2));
 float fringe=smoothstep(width-3.2,width+1.8,abs(x)+(n(float2(x*.25,z*.19))-.5)*4);
 float mud=smoothstep(.30,.54,mr + (broad-.5)*.46 - fringe*.65);
 float melt=smoothstep(.08,.35,mr)*(1-mud)*(1-fringe*.6);
 float iz=z+(broad-.5)*9+sin(x*1.3);
 float ir=smoothstep(181,198,iz)*(1-smoothstep(219,237,iz));
 float snowtongue=n(float2(x*.24,z*.13));float ice=smoothstep(.28,.74,ir+(snowtongue-.5)*.8-fringe*.8);
 float frost=smoothstep(.05,.42,ir)*(1-ice);
 float groundgrain=n(p*5.5)*.035;
 float grooves=pow(saturate(sin(x*6+sin(z*.7)*1.2+n(p*.6)*3)),12)*.045*mr*smoothstep(.35,.7,n(p*.7));
 float3 snow=_Snow.rgb*(.98+small*.04);
 snow=lerp(snow,float3(.40,.46,.47),melt*.5);
 float3 soil=_Earth.rgb*(.82+broad*.35+groundgrain)-grooves;
 float3 glacier=_Ice.rgb*(.88+n(p*.52)*.20);
 float veins=smoothstep(.91,.99,sin(z*.24+x*.72+n(p*.32)*3));glacier+=veins*float3(.025,.04,.04);
 float3 c=lerp(snow,soil,mud);c=lerp(c,lerp(snow,float3(.39,.57,.63),frost*.5),frost*.5);c=lerp(c,glacier,ice);
 float3 view=normalize(_WorldSpaceCameraPos-IN.worldPos);float3 light=normalize(_WorldSpaceLightPos0.xyz);
 float ripple=sin(z*11+x*2.8+sin(x*3.7)+_Time.y*.4);float3 N=normalize(float3(.06*sin(x*5+z),1,.08*ripple));
 float nh=saturate(dot(N,normalize(view+light)));float shine=pow(nh,28);
 float strokes=smoothstep(.65,.97,n(float2(x*3.5,z*18+_Time.y*.15)));
 float fresnel=pow(1-saturate(view.y),3);
 float3 skyReflection=lerp(float3(.46,.63,.82),float3(.89,.59,.73),_AlpineWarmProgress);
 float reflected=ice*fresnel*.60;
 c=lerp(c,skyReflection,reflected);
 o.Emission=ice*_AlpineWarmProgress*_AlpineGlintColor.rgb*shine*(.08+.45*strokes);
 o.Albedo=c;o.Metallic=0;o.Smoothness=lerp(.04,.82,ice);o.Smoothness=lerp(o.Smoothness,.09,mud);o.Alpha=1;
}
ENDCG
}Fallback "Diffuse"
}
