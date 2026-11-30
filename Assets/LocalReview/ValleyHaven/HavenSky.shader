Shader "Colex/HavenSky" {Properties {_SunDir("Sun direction",Vector)=(-.23,.115,.97,0) _Blend("Blend",Float)=1 _SunVisibility("Visible sun",Range(0,1))=1}
SubShader {Tags {"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"} Cull Off ZWrite Off Pass {CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct v {float4 pos:SV_POSITION;float3 dir:TEXCOORD0;};v vert(float4 p:POSITION){v o;o.pos=UnityObjectToClipPos(p);o.dir=p.xyz;return o;}
float4 _SunDir;float _Blend,_SunVisibility;
float4 frag(v i):SV_Target{float3 d=normalize(i.dir);float3 c=lerp(float3(.90,.62,.48),float3(.50,.53,.71),smoothstep(-.06,.45,d.y));c=lerp(float3(.60,.49,.57),c,smoothstep(-.3,0,d.y));float m=saturate(dot(d,normalize(_SunDir.xyz)));c+=(pow(m,26)*float3(.21,.10,.015)+pow(m,240)*float3(.55,.30,.075))*_SunVisibility;c=lerp(c,float3(1.8,1.48,.78),smoothstep(.9988,.99955,m)*_SunVisibility);return float4(c,1);}
ENDCG}}}
