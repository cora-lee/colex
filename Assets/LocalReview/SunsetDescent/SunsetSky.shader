Shader "Colex/SunsetDescentSky" {
Properties {_SunDir("Sun direction",Vector) =(-.32,.16,.934,0) _Warm("Warm",Range(0,1))=1}
SubShader {Tags {"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"} Cull Off ZWrite Off
Pass {CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct a {float4 vertex:POSITION;}; struct v {float4 pos:SV_POSITION;float3 dir:TEXCOORD0;};
v vert(a i){v o;o.pos=UnityObjectToClipPos(i.vertex);o.dir=i.vertex.xyz;return o;}
float4 _SunDir;float _Warm;
float4 frag(v i):SV_Target{float3 d=normalize(i.dir);float y=d.y;
 float3 horizon=lerp(float3(.83,.62,.70),float3(.64,.43,.49),_Warm);
 float3 mid=lerp(float3(.62,.60,.77),float3(.48,.46,.65),_Warm);
 float3 top=float3(.32,.42,.63);
 float3 c=lerp(horizon,mid,smoothstep(-.04,.22,y));c=lerp(c,top,smoothstep(.25,.9,y));
 c=lerp(float3(.46,.43,.61),c,smoothstep(-.35,.0,y));
 float mu=dot(d,normalize(_SunDir.xyz));float glow=pow(saturate(mu),140);float disc=smoothstep(.99975,.9999,mu);
 c+=pow(saturate(mu),10)*float3(.16,.07,.005)*_Warm; // Keep the broad warm sky, without the concentrated halo or disc.
 return float4(c,1);}
ENDCG}}
}
