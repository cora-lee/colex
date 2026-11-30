using UnityEngine;
[ExecuteAlways,RequireComponent(typeof(Camera))] public class RoadMist:MonoBehaviour {
 public Shader fogShader; public float roadBase; Material mat;
 void OnEnable(){GetComponent<Camera>().depthTextureMode|=DepthTextureMode.Depth;}
 void OnRenderImage(RenderTexture src,RenderTexture dst){
 if(!fogShader){Graphics.Blit(src,dst);return;}
 if(mat==null)mat=new Material(fogShader){hideFlags=HideFlags.HideAndDontSave};
 mat.SetFloat("_RoadBase",roadBase);var c=GetComponent<Camera>();mat.SetMatrix("_FogInvProjection",c.projectionMatrix.inverse);mat.SetMatrix("_FogWorldTransform",c.cameraToWorldMatrix);mat.SetColor("_MistColor",RenderSettings.fogColor);Graphics.Blit(src,dst,mat);
 }
 void OnDisable(){if(mat!=null)DestroyImmediate(mat);}
}