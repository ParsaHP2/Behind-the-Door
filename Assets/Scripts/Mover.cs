using System.Xml;
using UnityEngine;

public class Mover : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] float speed = 3;

     [SerializeField] private AudioSource footStepAudio;
    void Awake()
    {
        if (footStepAudio)
        {
            footStepAudio.playOnAwake = false;
            footStepAudio.Stop();
        }
    }

    // Update is called once per frame
    void Update()
    {

        Move();
    }

    void Move()
    {

        float xVal = Input.GetAxis("Horizontal") * speed * Time.deltaTime;
        float yVal = 0;
        float zVal = Input.GetAxis("Vertical") * speed * Time.deltaTime;

        transform.Translate(xVal, yVal, zVal);
        if (Input.GetKeyDown("w") || Input.GetKeyDown("s") || Input.GetKeyDown("a") || Input.GetKeyDown("d"))
        {
            if (footStepAudio && !footStepAudio.isPlaying) footStepAudio.Play();
        } else if (Input.GetKeyUp("w") || Input.GetKeyUp("s") || Input.GetKeyUp("a") || Input.GetKeyUp("d")) { 
            if (footStepAudio && footStepAudio.isPlaying) footStepAudio.Pause();
        }
        //if (footStepAudio && !footStepAudio.isPlaying) footStepAudio.Play();
    }
}
