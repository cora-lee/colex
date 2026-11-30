#include "UnityPBSLighting.cginc"
float _CaveSummitY;
float CaveShade(float3 w){
 float z=w.z<280?w.z:w.z<462.7?280+(w.z-280)/2.1:w.z-95.7;
 float t=max(0,z-280);float b=saturate(t/87);
 float x=1.150454+6.08*(1-exp(-t/14))+3*sin(t*.021)+48*pow(sin(b*3.14159265),2);
 float h=_CaveSummitY-32*smoothstep(280,500,z)-10*smoothstep(304,340,z);
 return smoothstep(293,302,z)*(1-smoothstep(343,352,z))*(1-smoothstep(lerp(14,28,smoothstep(305,315,z)),lerp(19,36,smoothstep(305,315,z)),(abs(w.x-x)-22*smoothstep(20,40,w.x-x)*smoothstep(302,313,z)*(1-smoothstep(339,348,z)))))*(1-smoothstep(17,24,w.y-h));
}
float CaveInterior(float3 w){float z=280+(w.z-280)/2.1;float h=_CaveSummitY-32*smoothstep(280,500,z)-10*smoothstep(304,340,z);return smoothstep(305,314,z)*(1-smoothstep(340,351,z))*CaveShade(w)*lerp(.18,1,smoothstep(-35,-3,w.y-h));}
struct SurfaceOutputCave {fixed3 Albedo;fixed3 Normal;half3 Emission;half Metallic;half Smoothness;half Occlusion;fixed Alpha;half Shade;half Interior;};
SurfaceOutputStandard CaveBase(SurfaceOutputCave s){SurfaceOutputStandard o;o.Albedo=s.Albedo;o.Normal=s.Normal;o.Emission=s.Emission;o.Metallic=s.Metallic;o.Smoothness=s.Smoothness;o.Occlusion=s.Occlusion;o.Alpha=s.Alpha;return o;}
inline half4 LightingCave(SurfaceOutputCave s,half3 viewDir,UnityGI gi){
 SurfaceOutputStandard b=CaveBase(s);
 if(_WorldSpaceLightPos0.w<.5)gi.light.color*=lerp(1,.10,s.Shade);
 gi.indirect.diffuse*=lerp(1,.23,s.Shade);gi.indirect.specular*=lerp(1,.12,s.Shade);
 #ifndef UNITY_PASS_FORWARDADD
 gi.indirect.diffuse+=half3(.34,.48,.56)*s.Interior;
 #endif
 return LightingStandard(b,viewDir,gi);
}
inline void LightingCave_GI(SurfaceOutputCave s,UnityGIInput data,inout UnityGI gi){SurfaceOutputStandard b=CaveBase(s);LightingStandard_GI(b,data,gi);}
