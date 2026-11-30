Shader "Colex/ValleyVeilV7" { SubShader { Tags { "Queue"="Transparent+1" "RenderType"="Transparent" } Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off Pass {CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct v2f{float4 pos:SV_POSITION;float3 world:TEXCOORD0;};v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.world=mul(unity_ObjectToWorld,v.vertex).xyz;return o;}
fixed4 frag(v2f i):SV_Target {float top=18+4*sin(i.world.x*.037+i.world.z*.02);float a=(1-smoothstep(-42,top,i.world.y))*smoothstep(-330,-290,i.world.x)*(1-smoothstep(-60,-24,i.world.x))*.27;return fixed4(.75,.81,.90,a);}
ENDCG }}}