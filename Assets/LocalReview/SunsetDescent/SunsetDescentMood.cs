using UnityEngine;
[ExecuteAlways,DefaultExecutionOrder(2100)]
public class SunsetDescentMood:MonoBehaviour{
 public Transform subject;public Light sun,fill;public Material sky;
 static Color C(string s){ColorUtility.TryParseHtmlString(s,out var c);return c;}
 public void Apply(float z){if(z<430||!sun||!sky)return;float t=Mathf.SmoothStep(0,1,Mathf.InverseLerp(430,492,z));
 sky.SetFloat("_Warm",Mathf.Lerp(.55f,1,t));RenderSettings.skybox=sky;
 RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
 RenderSettings.ambientSkyColor=Color.Lerp(C("#889ABD"),C("#788BB0"),t);
 RenderSettings.ambientEquatorColor=Color.Lerp(C("#8B8B9F"),C("#A08A8D"),t);
 RenderSettings.ambientGroundColor=C("#494C66");RenderSettings.ambientIntensity=1;
 var dir=new Vector3(-.32f,.075f,.944f).normalized;sky.SetVector("_SunDir",dir);sun.transform.rotation=Quaternion.LookRotation(-dir);sun.color=Color.Lerp(C("#FFDEC5"),C("#FFB064"),t);sun.intensity=1.1f;sun.shadowStrength=.72f;sun.shadows=LightShadows.Soft;sun.shadowBias=.04f;
 if(fill){fill.intensity=.22f;fill.color=C("#B8C9EA");}
 RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogColor=Color.Lerp(C("#C2B5CE"),C("#CBA8B2"),t);RenderSettings.fogStartDistance=75;RenderSettings.fogEndDistance=470;
 Shader.SetGlobalFloat("_AlpineWarmProgress",1);Shader.SetGlobalColor("_AlpineGlintColor",C("#FFE2BA"));
 }
 void LateUpdate(){if(subject)Apply(subject.position.z);}
}
