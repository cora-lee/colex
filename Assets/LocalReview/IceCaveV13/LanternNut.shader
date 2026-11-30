Shader "Colex/LanternNutV13" {
Properties {_Color("Color",Color)=(1,.7,.2,1) _Glow("Glow",Float)=.85}
SubShader {Tags {"RenderType"="Opaque"}
CGPROGRAM
#pragma surface surf Standard fullforwardshadows
struct Input {float3 worldPos;};fixed4 _Color;float _Glow;
void surf(Input IN,inout SurfaceOutputStandard o){o.Albedo=_Color.rgb;o.Emission=_Color.rgb*_Glow;o.Metallic=0;o.Smoothness=.16;o.Alpha=1;}
ENDCG
}Fallback "Diffuse"
}
