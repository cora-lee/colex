using UnityEngine;
[ExecuteAlways,DefaultExecutionOrder(1000)]
public class CaveLightingV13:MonoBehaviour {
 public DescendingDawnV12 dawn;public Transform subject;public float summitY;
 public void Apply(float z){if(!dawn)return;dawn.Apply(z);Shader.SetGlobalFloat("_CaveSummitY",summitY);}
 void LateUpdate(){if(!subject)return;float w=subject.position.z;Apply(w<280?w:w<462.7f?280+(w-280)/2.1f:w-95.7f);}
}
