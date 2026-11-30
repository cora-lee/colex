Shader "Colex/HavenGround" {
Properties { _Snow("Snow",Color)=(.48,.62,.69,1) _Earth("Earth",Color)=(.32,.23,.16,1) _Ice("Ice",Color)=(.25,.49,.65,1) }
SubShader {Tags {"RenderType"="Opaque"} LOD 200
CGPROGRAM
#pragma surface surf Cave fullforwardshadows
#include "../IceCaveV13/CaveSpatial.cginc"
#pragma target 3.0
struct Input {float3 worldPos;};fixed4 _Snow,_Earth,_Ice;float _AlpineWarmProgress;float4 _AlpineGlintColor;
float hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
float n(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
void surf(Input IN,inout SurfaceOutputCave o){
 float wz=IN.worldPos.z;float z=wz<280?wz:wz<462.7?280+(wz-280)/2.1:wz-95.7;float t=max(0,z-280);float center=1.150454+6.08*(1-exp(-t/14))+3*sin(t*.021);float bt=saturate((z-280)/87);center+=48*pow(sin(bt*3.14159265),2);float x=IN.worldPos.x-center;float2 p=float2(x,z);
 float broad=n(p*.37),small=n(p*1.8);float warp=(n(float2(x*.36,z*.095))-.5)*9+1.1*sin(x*1.4);
 float mz=z+warp;
 float mr=smoothstep(425,462,mz);
 float width=8.5+1.0*sin(z*.065)+.5*sin(z*.19)+smoothstep(490,510,z)*9;
 float fringe=smoothstep(width-3.2,width+1.8,abs(x)+(n(float2(x*.25,z*.19))-.5)*4);
 float mud=smoothstep(.30,.54,mr + (broad-.5)*.46 - fringe*.65);
 mud*=1-fringe;
 float melt=smoothstep(.08,.35,mr)*(1-mud)*(1-fringe*.6);
 float iz=z+(broad-.5)*9+sin(x*1.3);
 float ir=smoothstep(289,302,iz)*(1-smoothstep(333,360,iz));
 float snowtongue=n(float2(x*.24,z*.13));float ice=smoothstep(.28,.74,ir+(snowtongue-.5)*.8-fringe*.8);
 float cave=smoothstep(282,299,z)*(1-smoothstep(347,365,z));
 ice=max(ice,cave*(1-smoothstep(10,15,abs(x))));
 ice=max(ice,(1-smoothstep(350,380,iz))*smoothstep(340,350,iz)*(1-fringe));
 float frost=smoothstep(.05,.42,ir)*(1-ice);
 float groundgrain=n(p*5.5)*.035;
 float grooves=pow(saturate(sin(x*6+sin(z*.7)*1.2+n(p*.6)*3)),12)*.045*mr*smoothstep(.35,.7,n(p*.7));
 float3 snow=_Snow.rgb*(.98+small*.04);
 snow=lerp(snow,float3(.40,.46,.47),melt*.26);
 float3 soil=_Earth.rgb*(.82+broad*.35+groundgrain)-grooves;soil=lerp(soil,float3(.30,.34,.24),smoothstep(450,490,z)*fringe*.48);
 float3 glacier=_Ice.rgb*(.88+n(p*.52)*.20);
 float veins=smoothstep(.91,.99,sin(z*.24+x*.72+n(p*.32)*3));glacier+=veins*float3(.025,.04,.04);
 glacier=lerp(glacier,float3(.045,.23,.32)*(0.94+small*.10),smoothstep(296,306,z)*(1-smoothstep(339,351,z)));
 float3 c=lerp(snow,soil,mud);c=lerp(c,lerp(snow,float3(.39,.57,.63),frost*.5),frost*.5);c=lerp(c,glacier,ice);
 float3 view=normalize(_WorldSpaceCameraPos-IN.worldPos);float3 light=normalize(_WorldSpaceLightPos0.xyz);
 float ripple=sin(z*11+x*2.8+sin(x*3.7)+_Time.y*.4);float3 N=normalize(float3(.06*sin(x*5+z),1,.08*ripple));
 float nh=saturate(dot(N,normalize(view+light)));float shine=pow(nh,28);
 float strokes=smoothstep(.65,.97,n(float2(x*3.5,z*18+_Time.y*.15)));
 float fresnel=pow(1-saturate(view.y),3);
 float3 skyReflection=lerp(float3(.46,.63,.82),float3(.89,.59,.73),_AlpineWarmProgress);
 float inCave=smoothstep(296,306,z)*(1-smoothstep(339,351,z));
 float reflected=ice*fresnel*lerp(.60,.17,inCave);
 c=lerp(c,skyReflection,reflected);
 o.Emission=ice*_AlpineWarmProgress*_AlpineGlintColor.rgb*shine*(.05+.28*strokes)*(1-inCave*.85);
 o.Emission+=float3(.006,.02,.025)*cave*ice;
 float outside=smoothstep(430,454,wz)*(1-smoothstep(560,588,wz));
 float glitter=pow(hash(floor(IN.worldPos.xz*38)),120)*smoothstep(.1,.7,n(IN.worldPos.xz*.8));
 o.Emission+=outside*(1-ice)*(1-mud)*glitter*float3(.32,.20,.10);
 float green=smoothstep(574,604,wz+(broad-.5)*12)*(1-smoothstep(43,72,abs(x)+(broad-.5)*14));
 float3 turf=lerp(float3(.32,.43,.16),float3(.39,.49,.20),n(p*.08))*(.98+small*.04);
 c=lerp(c,turf,green);o.Emission*=1-green;
 o.Shade=CaveShade(IN.worldPos);o.Interior=CaveInterior(IN.worldPos);o.Occlusion=1;o.Albedo=c;o.Metallic=0;o.Smoothness=lerp(.04,lerp(.57,.28,inCave),ice);o.Smoothness=lerp(o.Smoothness,.09,mud);o.Alpha=1;
}
ENDCG
}Fallback "Diffuse"
}
