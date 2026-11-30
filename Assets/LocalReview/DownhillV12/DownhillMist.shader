
Shader "Hidden/Colex/DownhillMistV12" {Properties{_MainTex("Source",2D)="white"{}} SubShader{Cull Off ZWrite Off ZTest Always Pass{CGPROGRAM
#pragma vertex vert_img
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex;UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);float4x4 _FogInvProjection,_FogWorldTransform;float4 _MistColor;float _RoadBase;
fixed4 frag(v2f_img i):SV_Target {
 float4 col=tex2D(_MainTex,i.uv);float dep=SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,i.uv);float eye=LinearEyeDepth(dep);if(eye>950)return col;
 float4 r=mul(_FogInvProjection,float4(i.uv*2-1,1,1));float3 ray=r.xyz/abs(r.z);float3 w=mul(_FogWorldTransform,float4(ray*eye,1)).xyz;
 float z=w.z;float t=max(0,z-280);float h=_RoadBase-32*smoothstep(280,500,z);
 float x=w.x-(1.150454+6.08*(1-exp(-t/14))+3*sin(t*.021));float above=w.y-h;
 float corridor=1-smoothstep(22,65,abs(x));float height=1-smoothstep(5,22,above);
 float dist=distance(w,_WorldSpaceCameraPos);float far=smoothstep(48,135,dist);
 float wisps=.90+.10*sin(z*.19+w.x*.10+_Time.y*.06)*sin(z*.071-w.y*.24);
 float alpha=far*.72*corridor*height*wisps;
 col.rgb=lerp(col.rgb,_MistColor.rgb,alpha);return col;
}
ENDCG }}}