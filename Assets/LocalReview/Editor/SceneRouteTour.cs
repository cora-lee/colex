using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Mammoth;
using Object=UnityEngine.Object;
public static class SceneRouteTour {
 static string W=>Path.GetFullPath(Path.Combine(Application.dataPath,".."));
 static string D=>Path.Combine(W,"ArtReview/Generated");
 static Camera cam;static List<MeshCollider> probes;static DescendingDawnV12 dawn;static AlpineDawnProgressV10 up;static CaveLightingV13 cave;static SunsetDescentMood sunset;static HavenMood haven;
 static float S(float a,float b,float x)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,x));
 static float Param(float w)=>w<280?w:w<462.7f?280+(w-280)/2.1f:w-95.7f;
 static float X(float w){float z=Param(w),t=z-154;if(z<280)return .05f*t+11*Mathf.Sin(t*.046f);t=z-280;return .05f*126+11*Mathf.Sin(126*.046f)+6.08f*(1-Mathf.Exp(-t/14))+3*Mathf.Sin(t*.021f)+48*Mathf.Pow(Mathf.Sin(Mathf.PI*Mathf.Clamp01(t/87)),2);}
 static float Fallback(float w){float z=Param(w),a=Mathf.Min(z-154,72);float h=MammothRoute.Height(154)+.24f*a+.00025f*a*a+.025f*Mathf.Max(0,z-226)+.35f*Mathf.Sin(a*.065f);return h;}
 static Vector3 Ground(float w){float x=X(w),y=-999;foreach(var c in probes)if(c.Raycast(new Ray(new Vector3(x,300,w),Vector3.down),out var hit,600))y=Mathf.Max(y,hit.point.y);if(y< -900){y=Fallback(w);Debug.LogWarning("TOUR no floor at "+w);}return new Vector3(x,y,w);}
 class Mood {public Color sky,eq,ground,fog,sun,fill;public float si,fi,ss,fs,fe;public Quaternion sq;public Cubemap map;}
 static Mood State(){return new Mood{sky=RenderSettings.ambientSkyColor,eq=RenderSettings.ambientEquatorColor,ground=RenderSettings.ambientGroundColor,fog=RenderSettings.fogColor,sun=dawn.sun.color,fill=dawn.fill.color,si=dawn.sun.intensity,fi=dawn.fill.intensity,ss=dawn.sun.shadowStrength,fs=RenderSettings.fogStartDistance,fe=RenderSettings.fogEndDistance,sq=dawn.sun.transform.rotation};}
 static void ApplyMood(Mood a,Mood b,float t){RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;RenderSettings.ambientSkyColor=Color.Lerp(a.sky,b.sky,t);RenderSettings.ambientEquatorColor=Color.Lerp(a.eq,b.eq,t);RenderSettings.ambientGroundColor=Color.Lerp(a.ground,b.ground,t);RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogColor=Color.Lerp(a.fog,b.fog,t);RenderSettings.fogStartDistance=Mathf.Lerp(a.fs,b.fs,t);RenderSettings.fogEndDistance=Mathf.Lerp(a.fe,b.fe,t);dawn.sun.color=Color.Lerp(a.sun,b.sun,t);dawn.sun.intensity=Mathf.Lerp(a.si,b.si,t);dawn.sun.shadowStrength=Mathf.Lerp(a.ss,b.ss,t);dawn.sun.transform.rotation=Quaternion.Slerp(a.sq,b.sq,t);dawn.fill.color=Color.Lerp(a.fill,b.fill,t);dawn.fill.intensity=Mathf.Lerp(a.fi,b.fi,t);}
 static Mood[] moods;static float[] stops={90,135,190,240,280,415,465,568,614};static Material blendSky;static Cubemap meadowSun;
 static void Setup(){Directory.CreateDirectory(D);EditorSceneManager.OpenScene("Assets/Scenes/Cora_SunsetDescent_ArtSample.unity");cam=Camera.main;
 foreach(var c in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))c.gameObject.SetActive(false);
 foreach(var r in Object.FindFirstObjectByType<MammothController>().GetComponentsInChildren<Renderer>())r.enabled=false;
 foreach(var b in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))b.enabled=false;
 var mist=cam.GetComponent<RoadMist>();if(mist){mist.fogShader=Shader.Find("Hidden/Colex/RouteTourMist");mist.enabled=true;}
 probes=new List<MeshCollider>();foreach(var n in new[]{"Continuous valley floor and rising mountain flank","Wind scoured snow pass without constructed road borders","Continuous descent - shallow ice trough to forest and camp","Suspended curved ice chute"}){var go=GameObject.Find(n);if(!go){Debug.LogWarning("missing floor "+n);continue;}var c=go.AddComponent<MeshCollider>();c.sharedMesh=go.GetComponent<MeshFilter>().sharedMesh;probes.Add(c);}
 Physics.SyncTransforms();dawn=Object.FindFirstObjectByType<DescendingDawnV12>();cave=Object.FindFirstObjectByType<CaveLightingV13>();sunset=Object.FindFirstObjectByType<SunsetDescentMood>();haven=Object.FindFirstObjectByType<HavenMood>();
 dawn.sky=new Material(dawn.sky);sunset.sky=new Material(sunset.sky);haven.sky=new Material(haven.sky);up=new GameObject("Recording only uphill lighting").AddComponent<AlpineDawnProgressV10>();up.enabled=false;up.sun=dawn.sun;up.fill=dawn.fill;up.sky=new Material(AssetDatabase.LoadAssetAtPath<Material>("Assets/LocalReview/UphillV10/DawnSky.mat"));
 cam.fieldOfView=62;cam.nearClipPlane=.14f;cam.farClipPlane=1300;cam.clearFlags=CameraClearFlags.Skybox;cam.allowHDR=true;QualitySettings.shadowDistance=140;QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowResolution=ShadowResolution.High;
 var skyCam=new GameObject("Sky cubemap camera").AddComponent<Camera>();skyCam.enabled=false;skyCam.cullingMask=0;skyCam.clearFlags=CameraClearFlags.Skybox;skyCam.nearClipPlane=.1f;skyCam.farClipPlane=1500;skyCam.allowHDR=false;
 moods=new Mood[stops.Length];for(int i=0;i<stops.Length;i++){float w=stops[i];if(w<=280)up.Apply(w);else cave.Apply(Param(w));if(w>=465)sunset.Apply(w);if(w>=614)haven.Apply(w);moods[i]=State();if(w>=614){meadowSun=new Cubemap(256,TextureFormat.RGBA32,false);skyCam.RenderToCubemap(meadowSun);haven.sky.SetFloat("_SunVisibility",0);}var cub=new Cubemap(256,TextureFormat.RGBA32,false);skyCam.RenderToCubemap(cub);moods[i].map=cub;}Object.DestroyImmediate(skyCam.gameObject);blendSky=new Material(Shader.Find("Colex/RouteTourSky"));blendSky.SetTexture("_EndSun",meadowSun);blendSky.SetTexture("_EndBare",moods[moods.Length-1].map);
 cave.Apply(280);Shader.SetGlobalFloat("_CaveSummitY",cave.summitY);
 foreach(var p in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None))p.Simulate(1,true,true);
 var details=Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(r=>r.enabled&&r.bounds.center.z>270&&r.bounds.center.z<470).Select(r=>r.name+" "+r.bounds);File.WriteAllLines(Path.Combine(D,"cave_bounds.txt"),details);
 }
 static void Frame(float w,float t){Shader.SetGlobalFloat("_TourMistStrength",1-S(240,278,w));int j=0;while(j<stops.Length-2&&w>stops[j+1])j++;float f=S(stops[j],stops[j+1],w);ApplyMood(moods[j],moods[j+1],f);blendSky.SetTexture("_A",moods[j].map);blendSky.SetTexture("_B",moods[j+1].map);blendSky.SetFloat("_Blend",f);blendSky.SetFloat("_SunVisibility",S(600,614,w));RenderSettings.skybox=blendSky;
 Shader.SetGlobalFloat("_AlpineWarmProgress",.18f+.82f*S(92,219,w));Shader.SetGlobalColor("_AlpineGlintColor",Color.Lerp(new Color(.84f,.91f,1),new Color(1,.77f,.64f),S(92,219,w)));
 float cweight=S(292,312,Param(w))*(1-S(340,358,Param(w)));float end=S(583,625,w);
 var p=Ground(w-8);float h=Mathf.Lerp(6.4f,5.4f,cweight);h=Mathf.Lerp(h,13.8f,end);p+=Vector3.up*h;
 var look=Ground(w+13+end*13)+Vector3.up*Mathf.Lerp(2.8f,5.0f,end);p+=Vector3.right*Mathf.Lerp(1.1f,-6,end);cam.transform.position=p;cam.transform.LookAt(look);cam.fieldOfView=Mathf.Lerp(62,65,end);
 // Geometry stays intact. This camera deliberately follows the center of the route, with no gameplay input.
 }
 static Texture2D Read(RenderTexture rt){var prev=RenderTexture.active;RenderTexture.active=rt;var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);tex.Apply();RenderTexture.active=prev;return tex;}
 public static void Check(){Setup();var rt=new RenderTexture(1280,720,24){antiAliasing=2};rt.Create();cam.targetTexture=rt;float[] samples={90,112,135,165,205,240,275,297,320,345,370,400,425,450,480,525,567,593,614,634};foreach(float w in samples){Frame(w,0);cam.Render();var tex=Read(rt);File.WriteAllBytes(Path.Combine(D,"check_"+w+".png"),tex.EncodeToPNG());Object.DestroyImmediate(tex);}Debug.Log("TOUR_CHECK_DONE");}
 public static void Record(){Setup();const int fps=24,width=1280,height=720;const float duration=145;int frames=(int)(fps*duration);var rt=new RenderTexture(width,height,24){antiAliasing=2};rt.Create();cam.targetTexture=rt;var tex=new Texture2D(width,height,TextureFormat.RGB24,false);var prev=RenderTexture.active;RenderTexture.active=rt;
 string exe=Environment.GetEnvironmentVariable("COLEX_FFMPEG_PATH");if(string.IsNullOrWhiteSpace(exe))exe="ffmpeg";
 string output=Path.Combine(D,"full_walkthrough.mp4");
 var start=new System.Diagnostics.ProcessStartInfo(exe,"-y -f rawvideo -pix_fmt rgb24 -s 1280x720 -r 24 -i pipe:0 -vf vflip -c:v libx264 -preset fast -crf 20 -pix_fmt yuv420p -movflags +faststart \""+output+"\""){UseShellExecute=false,RedirectStandardInput=true,RedirectStandardError=true,CreateNoWindow=true};var proc=System.Diagnostics.Process.Start(start);var errors=new System.Text.StringBuilder();proc.ErrorDataReceived+=(s,e)=>{if(e.Data!=null)lock(errors)errors.AppendLine(e.Data);};proc.BeginErrorReadLine();var writer=proc.StandardInput.BaseStream;
 var bytes=new byte[width*height*3];var watch=System.Diagnostics.Stopwatch.StartNew();
 for(int i=0;i<frames;i++){float t=i/(float)fps;float u=Mathf.Clamp01((t-2)/137);float w=90+544*u;Frame(w,t);cam.Render();tex.ReadPixels(new Rect(0,0,width,height),0,0);tex.Apply(false,false);tex.GetRawTextureData<byte>().CopyTo(bytes);writer.Write(bytes,0,bytes.Length);if(i%120==0){Debug.Log("TOUR_PROGRESS "+i+"/"+frames+" world="+w+" elapsed="+watch.Elapsed.TotalSeconds);File.WriteAllText(Path.Combine(D,"progress.txt"),i+"/"+frames+" w="+w+" elapsed="+watch.Elapsed.TotalSeconds);}}
 writer.Flush();writer.Close();proc.WaitForExit();File.WriteAllText(Path.Combine(D,"encode.log"),errors.ToString());if(proc.ExitCode!=0)throw new Exception("Video encoder failed: "+proc.ExitCode);RenderTexture.active=prev;Object.DestroyImmediate(tex);Debug.Log("TOUR_VIDEO_DONE "+output);}
}
