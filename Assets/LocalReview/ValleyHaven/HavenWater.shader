Shader "Colex/HavenWater" {Properties {_Color("Water",Color)=(.18,.40,.41,1)}
SubShader {Tags {"RenderType"="Opaque"} CGPROGRAM
#pragma surface surf Standard fullforwardshadows
#pragma target 3.0
struct Input {float3 worldPos;float3 viewDir;};float4 _Color;
float hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
float n(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
void surf(Input IN,inout SurfaceOutputStandard o){float2 p=IN.worldPos.xz;float waves=n(float2(p.x*1.8,p.y*8+_Time.y*.3));float band=exp(-pow((p.x+19)/8,2));o.Albedo=lerp(_Color.rgb,float3(.59,.52,.40),band*.40)*(.95+.09*n(p*.5));o.Normal=normalize(float3(.018*sin(p.x*2.1+p.y),.025*(waves-.5),1));o.Metallic=0;o.Smoothness=.28;float flash=pow(saturate(waves),13);o.Emission=flash*band*float3(1.8,1.1,.48)+float3(.015,.025,.025);o.Alpha=1;}
ENDCG} Fallback "Diffuse"}
