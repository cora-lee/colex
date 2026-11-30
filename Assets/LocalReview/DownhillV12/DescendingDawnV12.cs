using UnityEngine;
[ExecuteAlways] public class DescendingDawnV12 : MonoBehaviour {
 public Transform subject; public Light sun,fill; public Material sky;
 static Color C(string h){ColorUtility.TryParseHtmlString(h,out var c);return c;}
 static Color Blend(string a,string b,float t)=>Color.Lerp(C(a),C(b),t);
 void LateUpdate(){if(subject!=null)Apply(subject.position.z);}
 public void Apply(float z){if(sky==null||sun==null)return;float t=Mathf.SmoothStep(0,1,Mathf.InverseLerp(300,510,z));
 sky.SetColor("_Top",Blend("#8C8EBF","#A4A1CB",t));sky.SetColor("_Mid",Blend("#CCB7D8","#D7BECD",t));sky.SetColor("_Horizon",Blend("#F2BACB","#F4CEB9",t));sky.SetColor("_Ground",Blend("#D5BAD8","#E0C8CF",t));sky.SetFloat("_MidHeight",.24f);sky.SetFloat("_SunGlow",.05f);RenderSettings.skybox=sky;
 RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;RenderSettings.ambientSkyColor=Blend("#C9B9D7","#CCC4D6",t);RenderSettings.ambientEquatorColor=Blend("#B8A3BD","#C2B0BF",t);RenderSettings.ambientGroundColor=Blend("#93839E","#A294A5",t);
 sun.color=Blend("#FFD3B7","#FFDDAC",t);sun.intensity=.78f;sun.shadowStrength=.40f;sun.transform.rotation=Quaternion.Slerp(Quaternion.Euler(22,170,0),Quaternion.Euler(26,132,0),t);
 if(fill!=null){fill.intensity=.18f;fill.color=C("#F8DBC9");}
 RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogColor=Blend("#DCC5DB","#E2CCDA",t);RenderSettings.fogStartDistance=55;RenderSettings.fogEndDistance=520;
 Shader.SetGlobalFloat("_AlpineWarmProgress",1);Shader.SetGlobalColor("_AlpineGlintColor",C("#FFC5A4"));
 }
}