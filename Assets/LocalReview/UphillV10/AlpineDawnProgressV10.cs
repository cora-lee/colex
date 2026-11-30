using UnityEngine;
[ExecuteAlways] public class AlpineDawnProgressV10 : MonoBehaviour {
 public Transform subject; public Light sun,fill; public Material sky;
 static Color C(string h){ColorUtility.TryParseHtmlString(h,out var c);return c;}
 static Color Blend(string a,string b,float t)=>Color.Lerp(C(a),C(b),t);
 void LateUpdate(){if(subject!=null)Apply(subject.position.z);}
 public void Apply(float z){if(sky==null||sun==null)return;float t=.18f+.82f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(92,219,z));
 sky.SetColor("_Top",Blend("#88A1D0","#8C8EBF",t));sky.SetColor("_Mid",Blend("#BCCCE7","#CCB7D8",t));sky.SetColor("_Horizon",Blend("#DED5E8","#F2BACB",t));sky.SetColor("_Ground",Blend("#DED5E8","#D5BAD8",t));sky.SetFloat("_MidHeight",.24f);sky.SetFloat("_SunGlow",.07f);RenderSettings.skybox=sky;
 RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;RenderSettings.ambientSkyColor=Blend("#B0B9D8","#C9B9D7",t);RenderSettings.ambientEquatorColor=Blend("#989FBE","#B8A3BD",t);RenderSettings.ambientGroundColor=Blend("#667B9E","#93839E",t);
 sun.color=Blend("#FFF0D6","#FFD3B7",t);sun.intensity=Mathf.Lerp(.74f,.78f,t);sun.shadowStrength=Mathf.Lerp(.55f,.43f,t);sun.transform.rotation=Quaternion.Slerp(Quaternion.Euler(28,38,0),Quaternion.Euler(22,170,0),Mathf.SmoothStep(0,1,Mathf.InverseLerp(92,219,z)));
 if(fill!=null){fill.intensity=.16f*t;fill.color=C("#F8DBC9");}
 RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogColor=Blend("#CDD8E8","#DCC5DB",t);RenderSettings.fogStartDistance=35;RenderSettings.fogEndDistance=440;
 Shader.SetGlobalFloat("_AlpineWarmProgress",t);Shader.SetGlobalColor("_AlpineGlintColor",Blend("#D8E9FF","#FFC5A4",t));
 }
}
