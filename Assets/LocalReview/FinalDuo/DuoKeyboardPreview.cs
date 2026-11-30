using UnityEngine;
using System.IO;
public class DuoKeyboardPreview : MonoBehaviour {
 public DuoAnimation animationData;
 public Transform[] mammothBones,squirrelBones;
 public LineRenderer[] hair;
 public Camera viewCamera;
 public float speed,distance,lateral;
 public int cameraMode=0;
 public string action="Idle";
 public int jumps,trunks,leftInputs,rightInputs;
 public float maxJumpLift;
 float actionTime,steering,leftPull,rightPull;
 const float JumpDuration=1.5f,TrunkDuration=1.6f;
 public bool Busy=>action=="Jump"||action=="Trunk";
 public bool TriggerJump(){if(Busy)return false;action="Jump";actionTime=0;jumps++;return true;}
 public bool TriggerTrunk(){if(Busy)return false;action="Trunk";actionTime=0;trunks++;return true;}
 void Start(){Application.targetFrameRate=60;jumps=trunks=leftInputs=rightInputs=0;maxJumpLift=0;ResetPreview();}
 public void ResetPreview(){speed=0;distance=8;lateral=0;action="Idle";actionTime=0;steering=leftPull=rightPull=0;RenderPose(0,0,0,0);Place();UpdateCamera(true);}
 void Update(){
  float dt=Mathf.Min(Time.deltaTime,.05f);
  if(Input.GetKeyDown(KeyCode.R))ResetPreview();
  if(Input.GetKeyDown(KeyCode.Tab))cameraMode=(cameraMode+1)%3;
  if(Input.GetKeyDown(KeyCode.Space))TriggerJump();
  if(Input.GetKeyDown(KeyCode.E))TriggerTrunk();
  if(Input.GetKeyDown(KeyCode.A)||Input.GetKeyDown(KeyCode.LeftArrow))leftInputs++;
  if(Input.GetKeyDown(KeyCode.D)||Input.GetKeyDown(KeyCode.RightArrow))rightInputs++;
  float steer=(Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow)?1:0)-(Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow)?1:0);
  steering=Mathf.MoveTowards(steering,steer,dt*4);
  leftPull=Mathf.MoveTowards(leftPull,Mathf.Max(0,-steer),dt*4);rightPull=Mathf.MoveTowards(rightPull,Mathf.Max(0,steer),dt*4);
  if(Input.GetKey(KeyCode.W)||Input.GetKey(KeyCode.UpArrow))speed+=dt*5;
  else if(Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow))speed-=dt*9;
  else speed=Mathf.MoveTowards(speed,0,dt*1.5f);
  speed=Mathf.Clamp(speed,0,12);distance=Mathf.Min(Mammoth.MammothRoute.FinishZ,distance+speed*dt);
  if(distance>=Mammoth.MammothRoute.FinishZ)speed=0;
  lateral=Mathf.Clamp(lateral+steering*dt*2.4f,-2.6f,2.6f);
  if(Busy){actionTime+=dt;if(actionTime>=(action=="Jump"?JumpDuration:TrunkDuration)){action="Idle";actionTime=0;}}
  RenderPose(action=="Jump"?actionTime/JumpDuration:0,action=="Trunk"?actionTime/TrunkDuration:0,leftPull,rightPull);
  Place();UpdateCamera(false);
 }
 void Place(){transform.position=new Vector3(lateral,Mammoth.MammothRoute.Height(distance)+.035f,distance);transform.rotation=Quaternion.Euler(0,steering*12,0);}
 public void RenderPose(float jump,float trunk,float left,float right){
  if(animationData==null)return;
  var frames=jump>0?animationData.jump:animationData.trunk;float t=jump>0?jump:trunk;
  float f=Mathf.Clamp01(t)*(frames.Length-1);int a=Mathf.FloorToInt(f),b=Mathf.Min(a+1,frames.Length-1);float w=f-a;
  for(int i=0;i<mammothBones.Length;i++)Set(mammothBones[i],frames[a].bones[i],frames[b].bones[i],w,Vector3.zero);
  Vector3 lift=mammothBones[animationData.rootIndex].localPosition-animationData.trunk[0].bones[animationData.rootIndex].p;
  maxJumpLift=Mathf.Max(maxJumpLift,lift.y);
  for(int i=0;i<squirrelBones.Length;i++){
   DuoPose rest=animationData.squirrelPoses[0].bones[i],l=animationData.squirrelPoses[1].bones[i],r=animationData.squirrelPoses[2].bones[i];
   squirrelBones[i].localPosition=rest.p+(l.p-rest.p)*left+(r.p-rest.p)*right+lift;
   squirrelBones[i].localRotation=Quaternion.Slerp(Quaternion.Slerp(rest.q,l.q,left),r.q,right);
  }
  for(int h=0;h<2;h++){
   var p=animationData.hairPoses[0].points;var lp=animationData.hairPoses[1].points;var rp=animationData.hairPoses[2].points;
   Vector3 root=p[h*2]+lift,grip=p[h*2+1]+(lp[h*2+1]-p[h*2+1])*left+(rp[h*2+1]-p[h*2+1])*right+lift;
   Vector3 c1=root+Vector3.up*.09f,c2=grip+Vector3.up*.035f+Vector3.back*.037f;
   for(int j=0;j<12;j++){float u=j/11f,v=1-u;hair[h].SetPosition(j,v*v*v*root+3*v*v*u*c1+3*v*u*u*c2+u*u*u*grip);}
  }
 }
 static void Set(Transform t,DuoPose a,DuoPose b,float f,Vector3 offset){t.localPosition=Vector3.Lerp(a.p,b.p,f)+offset;t.localRotation=Quaternion.Slerp(a.q,b.q,f);}
 public void UpdateCamera(bool snap){
  if(!viewCamera)return;
  Vector3 at=transform.position+Vector3.up*2.25f;
  Vector3 offset=cameraMode==0?new Vector3(7,4.7f,10):cameraMode==1?new Vector3(0,5,-10):new Vector3(2,5.5f,4.6f);
  if(cameraMode==2)at=transform.position+new Vector3(0,3.9f,.85f);
  Vector3 target=transform.position+offset;
  viewCamera.transform.position=snap?target:Vector3.Lerp(viewCamera.transform.position,target,1-Mathf.Exp(-Time.deltaTime*6));
  viewCamera.transform.LookAt(at);viewCamera.fieldOfView=cameraMode==2?34:46;
 }
 void OnGUI(){
  float sc=Mathf.Clamp(Screen.width/1400f,.75f,1.4f);GUI.matrix=Matrix4x4.Scale(Vector3.one*sc);
  GUI.Box(new Rect(16,16,535,105),"");var style=new GUIStyle(GUI.skin.label){fontSize=18};
  GUI.Label(new Rect(30,24,510,28),"COLEX  /  Mammoth + Scrat keyboard preview",style);
  GUI.Label(new Rect(30,53,510,24),"W / S  accelerate / brake     A / D  steer + pull hair");
  GUI.Label(new Rect(30,75,510,24),"SPACE  jump     E  trunk     TAB  camera     R  restart");
  GUI.Label(new Rect(30,97,510,24),$"{Mammoth.MammothRoute.SectionName(Mammoth.MammothRoute.Section(distance))}   Speed {speed:F1}   {distance:F0} / 512 m   {action}");
 }
#if UNITY_EDITOR
 void OnDisable(){if(Application.isPlaying)File.WriteAllText(Path.GetFullPath(Path.Combine(Application.dataPath,"../../../outputs/Characters_Unity_Keyboard/keyboard-session.txt")),$"Distance={distance}\nJumps={jumps}\nTrunks={trunks}\nLeft key presses={leftInputs}\nRight key presses={rightInputs}\nMax root lift={maxJumpLift}\n");}
#endif
}
