using UnityEngine;
[System.Serializable] public class DuoPose { public Vector3 p; public Quaternion q; }
[System.Serializable] public class DuoFrame { public DuoPose[] bones; }
[System.Serializable] public class DuoHair { public Vector3[] points; }
public class DuoAnimation : ScriptableObject {
 public DuoFrame[] trunk,jump,squirrelPoses;
 public DuoHair[] hairPoses;
 public int rootIndex;
}
