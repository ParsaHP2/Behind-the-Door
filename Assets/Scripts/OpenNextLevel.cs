using UnityEngine;
using UnityEngine.SceneManagement;

public class OpenNextLevel : MonoBehaviour
{


    private static int sceneToLoadIndex = 1;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(sceneToLoadIndex);
            sceneToLoadIndex++;
        }

    }
    /*
    void Start()
    { 
        OpenNextLevel.ResetIndex();
    }

    public static void ResetIndex(){
        sceneToLoadIndex = 1;
    }*/
    
}
