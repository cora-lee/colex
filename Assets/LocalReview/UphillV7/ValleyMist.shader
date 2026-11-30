Shader "Colex/ValleyMistV7" {SubShader {Tags {"Queue"="Transparent" "RenderType"="Transparent"} Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Back Pass {CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct v2f {float4 pos:SV_POSITION;float3 world:TEXCOORD0;float3 normal:TEXCOORD1;};v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.world=mul(unity_ObjectToWorld,v.vertex).xyz;o.normal=UnityObjectToWorldNormal(v.normal);return o;}
float hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}float n(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
fixed4 frag(v2f i):SV_Target {float x=i.world.x,z=i.world.z;float2 p=float2(x,z);float broad=n(p*.023),fine=n(p*.065);float edge=(1-smoothstep(-68,-18,x+(broad-.5)*18))*smoothstep(136,178,z)*(1-smoothstep(550,610,z))*(1-smoothstep(380,430,-x));float soft=n(p*.013+20);float facing=saturate(dot(normalize(i.normal),normalize(_WorldSpaceCameraPos-i.world)));float a=edge*.92*pow(facing,.65)*(.65+.35*broad);float light=saturate(dot(normalize(i.normal),normalize(float3(-.4,1,-.3))));float shade=saturate(.28*broad+.12*fine+.60*light);float3 col=lerp(float3(.72,.78,.89),float3(1,.96,.91),shade);return fixed4(col,a);}
ENDCG }}}