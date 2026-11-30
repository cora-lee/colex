Shader "Colex/ExteriorCliffMist" {Properties {_Opacity("Opacity",Float)=.4} SubShader {Tags {"Queue"="Transparent" "RenderType"="Transparent"} Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off Pass {CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
float _Opacity;struct v2f{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy;return o;}
fixed4 frag(v2f i):SV_Target{float2 uv=i.uv;float y=uv.y+.055*sin(uv.x*16)+.025*sin(uv.x*33);float a=smoothstep(0,.2,uv.x)*(1-smoothstep(.8,1,uv.x));a*=smoothstep(0,.22,y)*(1-smoothstep(.45,1,y));return fixed4(.74,.78,.87,a*_Opacity);}
ENDCG }}}
