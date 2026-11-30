Shader "Colex/MatteVertex" {
Properties { _Tint ("Tint", Color) = (1,1,1,1) }
SubShader { Tags { "RenderType"="Opaque" } LOD 200 Cull Off
CGPROGRAM
#pragma surface surf StandardSpecular fullforwardshadows vertex:vert addshadow
#pragma target 3.0
struct Input { float4 color : COLOR; };
fixed4 _Tint;
void vert(inout appdata_full v, out Input o) { UNITY_INITIALIZE_OUTPUT(Input,o); o.color=v.color; }
void surf(Input IN,inout SurfaceOutputStandardSpecular o) { o.Albedo=IN.color.rgb*_Tint.rgb; o.Specular=float3(.002,.002,.002); o.Smoothness=.02; o.Alpha=1; }
ENDCG
}
Fallback "Diffuse"
}
