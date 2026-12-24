using UnityEngine;

public interface ISpawnData<out T> where T : MonoBehaviour
{
    T Prefab { get; }
    Vector3 Position { get; }
    Quaternion Rotation { get; }
}