using UnityEngine;
using UnityEngine.SceneManagement;

public class GoodChoice : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene("LevelGood");
        }

    }
}
