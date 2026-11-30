using System;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Object=UnityEngine.Object;
public static class ArtReviewValidation {
 [MenuItem("Mammoth/Art Review/Validate Scene References")]
 public static void Run(){
  var report=new StringBuilder();
  foreach(var path in new[]{"Assets/Scenes/MammothAdventure.unity","Assets/Scenes/Cora_SunsetDescent_ArtSample.unity"}){
   EditorSceneManager.OpenScene(path);int missingScripts=0,missingMaterials=0,missingBones=0;
   foreach(var go in Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include,FindObjectsSortMode.None))missingScripts+=GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
   foreach(var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include,FindObjectsSortMode.None))foreach(var m in r.sharedMaterials)if(!m)missingMaterials++;
   foreach(var r in Object.FindObjectsByType<SkinnedMeshRenderer>(FindObjectsInactive.Include,FindObjectsSortMode.None))foreach(var b in r.bones)if(!b)missingBones++;
   report.AppendLine(path+": missing scripts="+missingScripts+", materials="+missingMaterials+", bones="+missingBones);
   if(missingScripts+missingMaterials+missingBones>0)throw new Exception(report.ToString());
  }
  var dir=Path.GetFullPath(Path.Combine(Application.dataPath,"../ArtReview/Generated"));Directory.CreateDirectory(dir);File.WriteAllText(Path.Combine(dir,"validation.txt"),report.ToString());Debug.Log("ART_REVIEW_VALIDATION_PASS\n"+report);
  SceneRouteTour.Check();
 }
}
