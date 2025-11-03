using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class BadOutcome : MonoBehaviour
{

    public float Delay = 6f;
    /*void Start()
    {
        StartCoroutine(DelayAction(6f));
        Invoke("OnTriggerEnter", 6.0f);
    }*/

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Invoke("PerformDelayedAction", 6.0f);
        }

    }

    void PerformDelayedAction()
    { 
        SceneManager.LoadScene("ScreenBad");
    }
}
