Shader "Colex/AcornHaloV11" {Properties{_Tint("Color",Color)=(1,.72,.25,1) _Star("Star",Float)=0} SubShader{Tags{"Queue"="Transparent" "RenderType"="Transparent"} Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off Pass{CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
float4 _Tint;float _Star;struct v2f{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};v2f vert(appdata_base v){v2f o;float3 p=UnityObjectToViewPos(float3(0,0,0));float2 sc=float2(length(unity_ObjectToWorld._m00_m10_m20),length(unity_ObjectToWorld._m01_m11_m21));p.xy+=v.vertex.xy*sc;o.pos=mul(UNITY_MATRIX_P,float4(p,1));o.uv=v.texcoord.xy;return o;}fixed4 frag(v2f i):SV_Target{float2 p=i.uv*2-1;float d=length(p);float halo=pow(saturate(1-d),2)*.52+exp(-pow((d-.55)*32,2))*.16;float star=pow(saturate(1-abs(p.x)),16)*pow(saturate(1-abs(p.y)),2)+pow(saturate(1-abs(p.y)),16)*pow(saturate(1-abs(p.x)),2);return float4(_Tint.rgb,lerp(halo,saturate(star),_Star)*_Tint.a);}
ENDCG }}}