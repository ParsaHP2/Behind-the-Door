using UnityEngine;
using UnityEngine.SceneManagement;

public class BadChoice : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene("LevelBad");
        }

    }
}
