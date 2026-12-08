using UnityEngine;

public class KeepCamera : MonoBehaviour
{
    void Start()
    {
    DontDestroyOnLoad(gameObject);
    }
}
