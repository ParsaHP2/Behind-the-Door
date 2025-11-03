using UnityEngine;
using UnityEngine.SceneManagement;

public class GoodOutcome : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene("ScreenGood");
        }

    }
}
