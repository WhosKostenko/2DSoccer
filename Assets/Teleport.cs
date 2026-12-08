
using UnityEngine;
using UnityEngine.SceneManagement;

public class Teleport : MonoBehaviour
{
    public int levelToLoad;

    private bool isLoading = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("SoccerBall") && !isLoading)
        {
            isLoading = true;
            SceneManager.LoadScene(levelToLoad);
        }
    }
}
