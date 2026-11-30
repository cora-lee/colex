using UnityEngine;
[ExecuteAlways,DefaultExecutionOrder(2200)]
public class HavenMood:MonoBehaviour {
 public Transform subject; public Light sun,fill; public Material sky;
 static Color C(string h){ColorUtility.TryParseHtmlString(h,out var c);return c;}
 public void Apply(float z){if(z<575||!sun||!sky)return;float t=Mathf.SmoothStep(0,1,Mathf.InverseLerp(575,614,z));
 RenderSettings.skybox=sky;sky.SetFloat("_Blend",t);sky.SetFloat("_SunVisibility",Mathf.SmoothStep(0,1,Mathf.InverseLerp(600,614,z)));var d=new Vector3(-.23f,.115f,.97f).normalized;sky.SetVector("_SunDir",d);
 sun.transform.rotation=Quaternion.Slerp(Quaternion.LookRotation(-new Vector3(-.32f,.075f,.944f).normalized),Quaternion.LookRotation(-new Vector3(-.44f,.43f,.82f).normalized),t);sun.color=Color.Lerp(C("#FFB064"),C("#FFC990"),t);sun.intensity=Mathf.Lerp(1.1f,1.27f,t);sun.shadowStrength=.65f;
 RenderSettings.ambientSkyColor=Color.Lerp(C("#788BB0"),C("#9EB3C6"),t);RenderSettings.ambientEquatorColor=Color.Lerp(C("#A08A8D"),C("#A39D8B"),t);RenderSettings.ambientGroundColor=C("#535B68");
 if(fill){fill.intensity=.26f;fill.color=C("#BFD9E6");}RenderSettings.fogColor=Color.Lerp(C("#CBA8B2"),C("#D9BCB1"),t);RenderSettings.fogStartDistance=100;RenderSettings.fogEndDistance=490;
 }
 void LateUpdate(){if(subject)Apply(subject.position.z);}
}
