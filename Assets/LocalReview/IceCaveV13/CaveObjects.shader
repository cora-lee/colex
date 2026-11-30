Shader "Colex/SpatialCaveObjectsV13" {
Properties {_Color("Color",Color)=(1,1,1,1) _Glossiness("Smoothness",Range(0,1))=.12 _EmissionColor("Emission",Color)=(0,0,0,1)}
SubShader {Tags {"RenderType"="Opaque"}
CGPROGRAM
#pragma surface surf Cave fullforwardshadows
#pragma target 3.0
#include "CaveSpatial.cginc"
float PortalRecess(float3 w){
 float t=max(0,(w.z-280)/2.1);float x=1.150454+6.08*(1-exp(-t/14))+3*sin(t*.021)+48*pow(sin(saturate(t/87)*3.14159265),2);
 float h=_CaveSummitY-32*smoothstep(280,500,280+t)-10*smoothstep(304,340,280+t);
 return smoothstep(311,318,w.z)*(1-smoothstep(330,336,w.z))*(1-smoothstep(18,24,abs(w.x-x)))*(1-smoothstep(15,22,w.y-h));
}
float3 PortalWarmBounce(float3 w){
 float t=max(0,(w.z-280)/2.1);
 float x=1.150454+6.08*(1-exp(-t/14))+3*sin(t*.021)+48*pow(sin(saturate(t/87)*3.14159265),2);
 float h=_CaveSummitY-32*smoothstep(280,500,280+t)-10*smoothstep(304,340,280+t);
 // A restrained warm rim around the opening, with a narrower falloff than the original.
 float dx=abs(w.x-x), y=w.y-h;
 float rim=exp(-pow((dx-12)/4.0,2))*exp(-pow((y-5)/7.5,2));
 rim+=.45*exp(-pow((y-14)/2.8,2))*exp(-pow(dx/11,4));
 float depth=exp(-pow((w.z-306)/6.0,2))*(1-smoothstep(315,320,w.z));
 return float3(.52,.29,.085)*saturate(rim)*depth;
}


struct Input {float3 worldPos;};fixed4 _Color;half _Glossiness;fixed4 _EmissionColor;
void surf(Input IN,inout SurfaceOutputCave o){o.Albedo=_Color.rgb*lerp(1,.11,PortalRecess(IN.worldPos));o.Emission=_EmissionColor.rgb+PortalWarmBounce(IN.worldPos);o.Metallic=0;o.Smoothness=_Glossiness;o.Occlusion=1;o.Alpha=1;o.Shade=CaveShade(IN.worldPos);o.Interior=CaveInterior(IN.worldPos);}
ENDCG
}Fallback "Diffuse"
}
