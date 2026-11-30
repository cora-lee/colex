using UnityEditor;
using UnityEditor.SceneManagement;
public static class SceneArtReviewMenu {
 [MenuItem("Mammoth/Art Review/Open Updated Scene")]
 public static void Open(){EditorSceneManager.OpenScene("Assets/Scenes/Cora_SunsetDescent_ArtSample.unity");}
 [MenuItem("Mammoth/Art Review/Render Route Screenshots")]
 public static void Screenshots(){SceneRouteTour.Check();}
 [MenuItem("Mammoth/Art Review/Record Environment Walkthrough")]
 public static void Record(){SceneRouteTour.Record();}
}
