Shader "Colex/RouteTourSky" {Properties {_A("A",Cube)=""{} _B("B",Cube)=""{} _Blend("Blend",Float)=0 _EndSun("Meadow sky with sun",Cube)=""{} _EndBare("Meadow sky without sun",Cube)=""{} _SunVisibility("Visible sun",Range(0,1))=0} SubShader {Tags {"Queue"="Background" "RenderType"="Background"} Cull Off ZWrite Off Pass {CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct v{float4 pos:SV_POSITION;float3 dir:TEXCOORD0;};v vert(float4 p:POSITION){v o;o.pos=UnityObjectToClipPos(p);o.dir=p.xyz;return o;}samplerCUBE _A,_B,_EndSun,_EndBare;float _Blend,_SunVisibility;float4 frag(v i):SV_Target{float4 c=lerp(texCUBE(_A,i.dir),texCUBE(_B,i.dir),_Blend);c.rgb+=(texCUBE(_EndSun,i.dir).rgb-texCUBE(_EndBare,i.dir).rgb)*_SunVisibility;return c;}
ENDCG}}}
