
using UnityEngine;
using UnityEngine.SceneManagement;

public class SpawnPoint : MonoBehaviour
{
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

void OnSceneLoaded(Scene scene, LoadSceneMode mode)
{
    GameObject spawnPoint = GameObject.Find("SpawnPoint");

    transform.position = spawnPoint.transform.position;

    Rigidbody2D rb = GetComponent<Rigidbody2D>();

    if (rb != null)
    {
        rb.position = spawnPoint.transform.position;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }

}
}
