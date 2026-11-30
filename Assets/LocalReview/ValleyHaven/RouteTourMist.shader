
Shader "Hidden/Colex/RouteTourMist" {Properties{_MainTex("Source",2D)="white"{}} SubShader{Cull Off ZWrite Off ZTest Always Pass{CGPROGRAM
#pragma vertex vert_img
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex;UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);float4x4 _FogInvProjection,_FogWorldTransform;float4 _MistColor;float _RoadBase;float _TourMistStrength;
fixed4 frag(v2f_img i):SV_Target {
 float4 col=tex2D(_MainTex,i.uv);float dep=SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,i.uv);float eye=LinearEyeDepth(dep);if(eye>950)return col;
 float4 r=mul(_FogInvProjection,float4(i.uv*2-1,1,1));float3 ray=r.xyz/abs(r.z);float3 w=mul(_FogWorldTransform,float4(ray*eye,1)).xyz;
 float z=w.z;float t=z-154;float a=min(t,72);float h=_RoadBase+.24*a+.00025*a*a+.025*max(0,t-72)+.35*sin(a*.065);
 float x=w.x-(.05*t+11*sin(t*.046));float above=w.y-h;
 float corridor=1-smoothstep(22,65,abs(x));float height=1-smoothstep(2,32,above);
 float dist=distance(w,_WorldSpaceCameraPos);float far=smoothstep(42,115,dist);
 float wisps=.88+.12*sin(z*.085+w.x*.07+_Time.y*.035)*sin(z*.043-w.y*.12);
 float alpha=far*.78*corridor*height*wisps*_TourMistStrength;
 // Cool shadow-toned haze obscures the road without a luminous pink band.
 float3 mistColor=lerp(_MistColor.rgb,float3(.30,.34,.43),.72);
 col.rgb=lerp(col.rgb,mistColor,alpha);return col;
}
ENDCG }}}