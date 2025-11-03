using UnityEngine;

public class OpenDoorTrigger : MonoBehaviour
{
    [SerializeField] private Transform door;

    [SerializeField] private GameObject EyeBall1;
    [SerializeField] private GameObject EyeBall2;

    [SerializeField] private GameObject Light;

    [SerializeField] private float openAngle = 90f;   // how far the door opens
    [SerializeField] private float openSpeed = 1f;    // how fast it opens

    [SerializeField] private AudioSource doorAudio;


    private Quaternion closedRotation;
    private Quaternion openRotation;
    private bool isOpening = false;

    void Start() {
        if (door == null)
        {
            Debug.LogError("Door reference not set on " + name);
            enabled = false;
            return;
        }

        closedRotation = door.localRotation;
        openRotation = Quaternion.Euler(door.localEulerAngles + new Vector3(0, 0, openAngle));
    }

    void Update()
    {
        if (isOpening)
        {
            door.localRotation = Quaternion.Slerp(door.localRotation, openRotation, Time.deltaTime * openSpeed);
        }
        else
        {
            door.localRotation = Quaternion.Slerp(door.localRotation, closedRotation, Time.deltaTime * openSpeed);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            isOpening = true;
        if (doorAudio && !doorAudio.isPlaying) doorAudio.Play();

        if (!EyeBall1 || !EyeBall2) { return; }
        EyeBall1.SetActive(false);
        EyeBall2.SetActive(false);
        if (!Light) { return; }
        Light.SetActive(false);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            isOpening = false;
    }
}
