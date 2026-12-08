using UnityEngine;
using UnityEngine.SceneManagement;

public class Teleport : MonoBehaviour
{
    public int levelToLoad;
    void Start(){

    }

    void Update()
    {

    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        SceneManager.LoadScene(levelToLoad);

    }

}


